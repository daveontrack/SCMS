using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using SCMS.Api.Data;
using SCMS.Api.DTOs;
using SCMS.Api.Models;
using System.Security.Claims;

namespace SCMS.Api.Services;

public class CustomerService : ICustomerService
{
    private readonly AppDbContext _db;
    private readonly IAuditService _audit;
    private readonly IHttpContextAccessor _http;

    public CustomerService(AppDbContext db, IAuditService audit, IHttpContextAccessor http)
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

    public async Task<(List<Customer> Items, int TotalCount)> GetAllAsync(
        string? search = null,
        bool? isActive = null,
        int page = 1,
        int pageSize = 20)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 100) pageSize = 100;

        var query = _db.Customers.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(c =>
                c.Name.ToLower().Contains(term) ||
                (c.Phone != null && c.Phone.ToLower().Contains(term)));
        }

        if (isActive.HasValue)
        {
            query = query.Where(c => c.IsActive == isActive.Value);
        }

        var total = await query.CountAsync();
        var items = await query
            .OrderBy(c => c.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, total);
    }

    public async Task<Customer?> GetByIdAsync(Guid id)
    {
        return await _db.Customers.FindAsync(id);
    }

    public async Task<Customer> CreateAsync(CreateCustomerRequest request)
    {
        var customer = new Customer
        {
            Name = request.Name,
            Phone = request.Phone,
            Address = request.Address,
            Notes = request.Notes
        };

        _db.Customers.Add(customer);
        await _db.SaveChangesAsync();

        var (uid, uname) = CurrentUser();
        await _audit.LogAsync(uid, uname, "CustomerCreated", "Customer", customer.Id.ToString(), true,
            new { customer.Name });

        return customer;
    }

    public async Task<Customer?> UpdateAsync(Guid id, UpdateCustomerRequest request)
    {
        var customer = await _db.Customers.FindAsync(id);
        if (customer is null)
        {
            return null;
        }

        if (request.Name is not null)
        {
            customer.Name = request.Name;
        }

        if (request.Phone is not null)
        {
            customer.Phone = request.Phone;
        }

        if (request.Address is not null)
        {
            customer.Address = request.Address;
        }

        if (request.Notes is not null)
        {
            customer.Notes = request.Notes;
        }

        if (request.IsActive.HasValue)
        {
            customer.IsActive = request.IsActive.Value;
        }

        customer.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        var (uid, uname) = CurrentUser();
        await _audit.LogAsync(uid, uname, "CustomerUpdated", "Customer", customer.Id.ToString(), true,
            new { customer.Name, customer.IsActive });

        return customer;
    }

    public async Task<bool> DeactivateAsync(Guid id)
    {
        var customer = await _db.Customers.FindAsync(id);
        if (customer is null)
        {
            return false;
        }

        customer.IsActive = false;
        customer.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        var (uid, uname) = CurrentUser();
        await _audit.LogAsync(uid, uname, "CustomerUpdated", "Customer", customer.Id.ToString(), true,
            new { customer.Name, IsActive = false, Action = "Deactivate" });

        return true;
    }

    public async Task<bool> IsPhoneDuplicateAsync(string? phone, Guid? excludeId = null)
    {
        if (string.IsNullOrWhiteSpace(phone))
        {
            return false;
        }

        var query = _db.Customers.Where(c => c.Phone == phone);
        if (excludeId.HasValue)
        {
            query = query.Where(c => c.Id != excludeId.Value);
        }
        return await query.AnyAsync();
    }
}