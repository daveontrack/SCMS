using Microsoft.EntityFrameworkCore;
using SCMS.Api.Data;
using SCMS.Api.DTOs;
using SCMS.Api.Models;

namespace SCMS.Api.Services;

public class DiscountService : IDiscountService
{
    private readonly AppDbContext _db;
    private readonly IAuditService _audit;

    public DiscountService(AppDbContext db, IAuditService audit)
    {
        _db = db;
        _audit = audit;
    }

    public async Task<(List<DiscountResponse> Items, int TotalCount)> GetAllAsync(int page, int pageSize, bool? active)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 100) pageSize = 100;

        var q = _db.Discounts.AsNoTracking();
        if (active.HasValue) q = q.Where(d => d.IsActive == active.Value);

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(d => d.CreatedAt).Skip((page - 1) * pageSize).Take(pageSize)
            .Select(d => ToResponse(d)).ToListAsync();
        return (items, total);
    }

    public async Task<DiscountResponse?> GetByIdAsync(Guid id)
    {
        var d = await _db.Discounts.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        return d is null ? null : ToResponse(d);
    }

    public async Task<DiscountResponse> CreateAsync(CreateDiscountRequest request, Guid createdByUserId)
    {
        Validate(request);
        await ValidateReferencesAsync(request);

        var entity = new Discount
        {
            Name = request.Name.Trim(),
            Type = request.Type,
            Scope = request.Scope,
            Value = request.Value,
            ProductId = request.ProductId,
            CategoryId = request.CategoryId,
            StartDate = DateTime.SpecifyKind(request.StartDate, DateTimeKind.Utc),
            EndDate = DateTime.SpecifyKind(request.EndDate, DateTimeKind.Utc),
            IsActive = request.IsActive,
            MaxDiscount = request.MaxDiscount,
            CreatedByUserId = createdByUserId
        };

        _db.Discounts.Add(entity);
        await _db.SaveChangesAsync();

        await _audit.LogAsync(createdByUserId, null, "DiscountCreate", "Discount", entity.Id.ToString(), true, new { entity.Name, entity.Type, entity.Value });

        return ToResponse(entity);
    }

    public async Task<DiscountResponse?> UpdateAsync(Guid id, UpdateDiscountRequest request, Guid updatedByUserId)
    {
        var entity = await _db.Discounts.FirstOrDefaultAsync(d => d.Id == id);
        if (entity is null) return null;

        Validate(request);
        await ValidateReferencesAsync(request);

        entity.Name = request.Name.Trim();
        entity.Type = request.Type;
        entity.Scope = request.Scope;
        entity.Value = request.Value;
        entity.ProductId = request.ProductId;
        entity.CategoryId = request.CategoryId;
        entity.StartDate = DateTime.SpecifyKind(request.StartDate, DateTimeKind.Utc);
        entity.EndDate = DateTime.SpecifyKind(request.EndDate, DateTimeKind.Utc);
        entity.IsActive = request.IsActive;
        entity.MaxDiscount = request.MaxDiscount;
        entity.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        await _audit.LogAsync(updatedByUserId, null, "DiscountUpdate", "Discount", entity.Id.ToString(), true, new { entity.Name, entity.Value });

        return ToResponse(entity);
    }

    public async Task<Discount?> GetActiveValidAsync(Guid id, DateTime now)
    {
        var d = await _db.Discounts.FirstOrDefaultAsync(x => x.Id == id);
        if (d is null || !d.IsActive) return null;
        if (now < d.StartDate || now >= d.EndDate) return null;
        return d;
    }

    private static void Validate(CreateDiscountRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name)) throw new ArgumentException("Name required");
        if (request.EndDate <= request.StartDate) throw new ArgumentException("EndDate must be after StartDate");
        if (request.Type == DiscountType.Percentage)
        {
            if (request.Value <= 0 || request.Value > 100) throw new ArgumentException("Percentage must be 1-100");
        }
        else
        {
            if (request.Value <= 0) throw new ArgumentException("Fixed amount must be positive");
        }
        if (request.MaxDiscount.HasValue && request.MaxDiscount.Value < 0) throw new ArgumentException("MaxDiscount nonnegative");
    }

    private async Task ValidateReferencesAsync(CreateDiscountRequest request)
    {
        if (request.Scope == DiscountScope.Product)
        {
            if (request.ProductId is null) throw new ArgumentException("ProductId required");
            var exists = await _db.Products.AnyAsync(p => p.Id == request.ProductId.Value);
            if (!exists) throw new KeyNotFoundException("Product not found");
        }
        if (request.Scope == DiscountScope.Category)
        {
            if (request.CategoryId is null) throw new ArgumentException("CategoryId required");
            var exists = await _db.Categories.AnyAsync(c => c.Id == request.CategoryId.Value);
            if (!exists) throw new KeyNotFoundException("Category not found");
        }
    }

    private static DiscountResponse ToResponse(Discount d) => new()
    {
        Id = d.Id,
        Name = d.Name,
        Type = d.Type,
        Scope = d.Scope,
        Value = d.Value,
        ProductId = d.ProductId,
        CategoryId = d.CategoryId,
        StartDate = d.StartDate,
        EndDate = d.EndDate,
        IsActive = d.IsActive,
        MaxDiscount = d.MaxDiscount
    };
}