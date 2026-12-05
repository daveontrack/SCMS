using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using SCMS.Api.Data;
using SCMS.Api.DTOs;
using SCMS.Api.Models;
using System.Security.Claims;

namespace SCMS.Api.Services;

public class CategoryService : ICategoryService
{
    private readonly AppDbContext _db;
    private readonly IAuditService _audit;
    private readonly IHttpContextAccessor _http;

    public CategoryService(AppDbContext db, IAuditService audit, IHttpContextAccessor http)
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

    public async Task<List<Category>> GetAllAsync(bool includeInactive = false)
    {
        var query = _db.Categories.AsQueryable();
        if (!includeInactive)
        {
            query = query.Where(c => c.IsActive);
        }
        return await query.OrderBy(c => c.Name).ToListAsync();
    }

    public async Task<Category?> GetByIdAsync(Guid id)
    {
        return await _db.Categories.FindAsync(id);
    }

    public async Task<Category> CreateAsync(CreateCategoryRequest request)
    {
        if (await _db.Categories.AnyAsync(c => c.Name == request.Name))
        {
            throw new InvalidOperationException("A category with this name already exists.");
        }

        var category = new Category
        {
            Name = request.Name,
            Description = request.Description
        };

        _db.Categories.Add(category);
        await _db.SaveChangesAsync();

        var (uid, uname) = CurrentUser();
        await _audit.LogAsync(uid, uname, "CategoryCreated", "Category", category.Id.ToString(), true,
            new { category.Name });

        return category;
    }

    public async Task<Category?> UpdateAsync(Guid id, UpdateCategoryRequest request)
    {
        var category = await _db.Categories.FindAsync(id);
        if (category is null)
        {
            return null;
        }

        if (request.Name is not null && request.Name != category.Name)
        {
            if (await _db.Categories.AnyAsync(c => c.Name == request.Name && c.Id != id))
            {
                throw new InvalidOperationException("A category with this name already exists.");
            }
            category.Name = request.Name;
        }

        if (request.Description is not null)
        {
            category.Description = request.Description;
        }

        if (request.IsActive.HasValue)
        {
            category.IsActive = request.IsActive.Value;
        }

        category.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        var (uid, uname) = CurrentUser();
        await _audit.LogAsync(uid, uname, "CategoryUpdated", "Category", category.Id.ToString(), true,
            new { category.Name, category.IsActive });

        return category;
    }

    public async Task<bool> DeactivateAsync(Guid id)
    {
        var category = await _db.Categories.FindAsync(id);
        if (category is null)
        {
            return false;
        }

        category.IsActive = false;
        category.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        var (uid, uname) = CurrentUser();
        await _audit.LogAsync(uid, uname, "CategoryUpdated", "Category", category.Id.ToString(), true,
            new { category.Name, IsActive = false, Action = "Deactivate" });

        return true;
    }
}