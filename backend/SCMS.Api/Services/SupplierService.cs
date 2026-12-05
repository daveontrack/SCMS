using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using SCMS.Api.Data;
using SCMS.Api.DTOs;
using SCMS.Api.Models;
using System.Security.Claims;

namespace SCMS.Api.Services;

public class SupplierService : ISupplierService
{
    private readonly AppDbContext _db;
    private readonly IAuditService _audit;
    private readonly IHttpContextAccessor _http;

    public SupplierService(AppDbContext db, IAuditService audit, IHttpContextAccessor http)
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

    public async Task<(List<Supplier> Items, int TotalCount)> GetAllAsync(
        string? search = null,
        bool? isActive = null,
        int page = 1,
        int pageSize = 20)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 100) pageSize = 100;

        var query = _db.Suppliers.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(s =>
                s.Name.ToLower().Contains(term) ||
                (s.ContactPerson != null && s.ContactPerson.ToLower().Contains(term)) ||
                (s.Phone != null && s.Phone.ToLower().Contains(term)) ||
                (s.Email != null && s.Email.ToLower().Contains(term)));
        }

        if (isActive.HasValue)
        {
            query = query.Where(s => s.IsActive == isActive.Value);
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderBy(s => s.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, total);
    }

    public async Task<Supplier?> GetByIdAsync(Guid id)
    {
        return await _db.Suppliers.FindAsync(id);
    }

    public async Task<Supplier> CreateAsync(CreateSupplierRequest request)
    {
        if (await _db.Suppliers.AnyAsync(s => s.Name == request.Name))
        {
            throw new InvalidOperationException("A supplier with this name already exists.");
        }

        var supplier = new Supplier
        {
            Name = request.Name,
            ContactPerson = request.ContactPerson,
            Phone = request.Phone,
            Email = request.Email,
            Address = request.Address,
            Notes = request.Notes
        };

        _db.Suppliers.Add(supplier);
        await _db.SaveChangesAsync();

        var (uid, uname) = CurrentUser();
        await _audit.LogAsync(uid, uname, "SupplierCreated", "Supplier", supplier.Id.ToString(), true,
            new { supplier.Name });

        return supplier;
    }

    public async Task<Supplier?> UpdateAsync(Guid id, UpdateSupplierRequest request)
    {
        var supplier = await _db.Suppliers.FindAsync(id);
        if (supplier is null)
        {
            return null;
        }

        if (request.Name is not null && request.Name != supplier.Name)
        {
            if (await _db.Suppliers.AnyAsync(s => s.Name == request.Name && s.Id != id))
            {
                throw new InvalidOperationException("A supplier with this name already exists.");
            }
            supplier.Name = request.Name;
        }

        if (request.ContactPerson is not null)
        {
            supplier.ContactPerson = request.ContactPerson;
        }

        if (request.Phone is not null)
        {
            supplier.Phone = request.Phone;
        }

        if (request.Email is not null)
        {
            supplier.Email = request.Email;
        }

        if (request.Address is not null)
        {
            supplier.Address = request.Address;
        }

        if (request.Notes is not null)
        {
            supplier.Notes = request.Notes;
        }

        if (request.IsActive.HasValue)
        {
            supplier.IsActive = request.IsActive.Value;
        }

        supplier.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        var (uid, uname) = CurrentUser();
        await _audit.LogAsync(uid, uname, "SupplierUpdated", "Supplier", supplier.Id.ToString(), true,
            new { supplier.Name, supplier.IsActive });

        return supplier;
    }

    public async Task<bool> DeactivateAsync(Guid id)
    {
        var supplier = await _db.Suppliers.FindAsync(id);
        if (supplier is null)
        {
            return false;
        }

        supplier.IsActive = false;
        supplier.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        var (uid, uname) = CurrentUser();
        await _audit.LogAsync(uid, uname, "SupplierUpdated", "Supplier", supplier.Id.ToString(), true,
            new { supplier.Name, IsActive = false, Action = "Deactivate" });

        return true;
    }
}