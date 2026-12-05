using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using SCMS.Api.Data;
using SCMS.Api.DTOs;
using SCMS.Api.Models;
using System.Security.Claims;

namespace SCMS.Api.Services;

public class ProductService : IProductService
{
    private readonly AppDbContext _db;
    private readonly IAuditService _audit;
    private readonly IHttpContextAccessor _http;

    public ProductService(AppDbContext db, IAuditService audit, IHttpContextAccessor http)
    {
        _db = db;
        _audit = audit;
        _http = http;
    }

    private (Guid? userId, string? username) CurrentUser()
    {
        var u = _http.HttpContext?.User;
        var idStr = u?.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? u?.FindFirst("sub")?.Value;
        Guid? id = Guid.TryParse(idStr, out var g) ? g : null;
        return (id, u?.Identity?.Name);
    }

    public async Task<(List<Product> Items, int TotalCount)> GetAllAsync(
        string? search = null,
        Guid? categoryId = null,
        bool? isActive = null,
        int page = 1,
        int pageSize = 20)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 100) pageSize = 100;

        var query = _db.Products.Include(p => p.Category).AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(p =>
                p.Name.ToLower().Contains(term) ||
                p.Sku.ToLower().Contains(term));
        }

        if (categoryId.HasValue)
        {
            query = query.Where(p => p.CategoryId == categoryId.Value);
        }

        if (isActive.HasValue)
        {
            query = query.Where(p => p.IsActive == isActive.Value);
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderBy(p => p.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, total);
    }

    public async Task<Product?> GetByIdAsync(Guid id)
    {
        return await _db.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<Product> CreateAsync(CreateProductRequest request)
    {
        if (await _db.Products.AnyAsync(p => p.Sku == request.Sku))
        {
            throw new InvalidOperationException("A product with this SKU already exists.");
        }

        var category = await _db.Categories.FindAsync(request.CategoryId);
        if (category is null || !category.IsActive)
        {
            throw new InvalidOperationException("The selected category does not exist or is inactive.");
        }

        var product = new Product
        {
            Sku = request.Sku,
            Name = request.Name,
            CategoryId = request.CategoryId,
            Unit = request.Unit,
            CostPrice = request.CostPrice,
            SellingPrice = request.SellingPrice
        };

        _db.Products.Add(product);
        await _db.SaveChangesAsync();

        await _db.Entry(product).Reference(p => p.Category).LoadAsync();

        var (uid, uname) = CurrentUser();
        await _audit.LogAsync(uid, uname, "ProductCreated", "Product", product.Id.ToString(), true,
            new { product.Sku, product.Name, product.CategoryId });

        return product;
    }

    public async Task<Product?> UpdateAsync(Guid id, UpdateProductRequest request)
    {
        var product = await _db.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.Id == id);
        if (product is null)
        {
            return null;
        }

        if (request.Sku is not null && request.Sku != product.Sku)
        {
            if (await _db.Products.AnyAsync(p => p.Sku == request.Sku && p.Id != id))
            {
                throw new InvalidOperationException("A product with this SKU already exists.");
            }
            product.Sku = request.Sku;
        }

        if (request.Name is not null)
        {
            product.Name = request.Name;
        }

        if (request.CategoryId.HasValue && request.CategoryId.Value != product.CategoryId)
        {
            var category = await _db.Categories.FindAsync(request.CategoryId.Value);
            if (category is null || !category.IsActive)
            {
                throw new InvalidOperationException("The selected category does not exist or is inactive.");
            }
            product.CategoryId = request.CategoryId.Value;
            await _db.Entry(product).Reference(p => p.Category).LoadAsync();
        }

        if (request.Unit is not null)
        {
            product.Unit = request.Unit;
        }

        if (request.CostPrice.HasValue)
        {
            product.CostPrice = request.CostPrice.Value;
        }

        if (request.SellingPrice.HasValue)
        {
            product.SellingPrice = request.SellingPrice.Value;
        }

        if (request.IsActive.HasValue)
        {
            product.IsActive = request.IsActive.Value;
        }

        product.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        var (uid, uname) = CurrentUser();
        await _audit.LogAsync(uid, uname, "ProductUpdated", "Product", product.Id.ToString(), true,
            new { product.Sku, product.Name, product.IsActive });

        return product;
    }

    public async Task<bool> DeactivateAsync(Guid id)
    {
        var product = await _db.Products.FindAsync(id);
        if (product is null)
        {
            return false;
        }

        product.IsActive = false;
        product.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        var (uid, uname) = CurrentUser();
        await _audit.LogAsync(uid, uname, "ProductDeactivated", "Product", product.Id.ToString(), true,
            new { product.Sku, product.Name });

        return true;
    }
}