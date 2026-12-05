using Microsoft.EntityFrameworkCore;
using SCMS.Api.Data;
using SCMS.Api.DTOs;
using SCMS.Api.Models;

namespace SCMS.Api.Services;

public class CustomerActivityService : ICustomerActivityService
{
    private readonly AppDbContext _db;
    private readonly IAuditService _audit;

    public CustomerActivityService(AppDbContext db, IAuditService audit)
    {
        _db = db;
        _audit = audit;
    }

    public async Task<(List<CustomerActivityResponse> Items, int TotalCount)> GetAllAsync(
        Guid customerId, int page, int pageSize, ActivityType? type, DateTime? from, DateTime? to)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 100) pageSize = 100;

        var customerExists = await _db.Customers.AnyAsync(c => c.Id == customerId);
        if (!customerExists)
            throw new KeyNotFoundException("Customer not found");

        var q = _db.CustomerActivities.AsNoTracking()
            .Where(a => a.CustomerId == customerId);

        if (type.HasValue)
            q = q.Where(a => a.ActivityType == type.Value);

        if (from.HasValue)
        {
            var f = DateTime.SpecifyKind(from.Value.Date, DateTimeKind.Utc);
            q = q.Where(a => a.ActivityDate >= f);
        }
        if (to.HasValue)
        {
            var t = DateTime.SpecifyKind(to.Value.Date.AddDays(1), DateTimeKind.Utc);
            q = q.Where(a => a.ActivityDate < t);
        }

        var total = await q.CountAsync();

        var items = await q
            .OrderByDescending(a => a.ActivityDate)
            .ThenByDescending(a => a.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(a => new CustomerActivityResponse
            {
                Id = a.Id,
                CustomerId = a.CustomerId,
                ActivityType = a.ActivityType,
                Subject = a.Subject,
                Description = a.Description,
                ActivityDate = a.ActivityDate,
                CreatedAt = a.CreatedAt,
                CreatedByUserId = a.CreatedByUserId,
                CreatedByUserName = a.CreatedByUser != null ? a.CreatedByUser.FullName : null,
                AssignedToUserId = a.AssignedToUserId,
                AssignedToUserName = a.AssignedToUser != null ? a.AssignedToUser.FullName : null
            })
            .ToListAsync();

        return (items, total);
    }

    public async Task<CustomerActivityResponse?> GetByIdAsync(Guid customerId, Guid activityId)
    {
        var a = await _db.CustomerActivities.AsNoTracking()
            .Include(x => x.CreatedByUser)
            .Include(x => x.AssignedToUser)
            .FirstOrDefaultAsync(x => x.Id == activityId && x.CustomerId == customerId);

        if (a is null) return null;

        return new CustomerActivityResponse
        {
            Id = a.Id,
            CustomerId = a.CustomerId,
            ActivityType = a.ActivityType,
            Subject = a.Subject,
            Description = a.Description,
            ActivityDate = a.ActivityDate,
            CreatedAt = a.CreatedAt,
            CreatedByUserId = a.CreatedByUserId,
            CreatedByUserName = a.CreatedByUser?.FullName,
            AssignedToUserId = a.AssignedToUserId,
            AssignedToUserName = a.AssignedToUser?.FullName
        };
    }

    public async Task<CustomerActivityResponse> CreateAsync(Guid customerId, Guid createdByUserId, CreateCustomerActivityRequest request)
    {
        var customerExists = await _db.Customers.AnyAsync(c => c.Id == customerId);
        if (!customerExists)
            throw new KeyNotFoundException("Customer not found");

        if (request.AssignedToUserId.HasValue)
        {
            var userExists = await _db.Users.AnyAsync(u => u.Id == request.AssignedToUserId.Value);
            if (!userExists)
                throw new KeyNotFoundException("Assigned user not found");
        }

        var entity = new CustomerActivity
        {
            CustomerId = customerId,
            ActivityType = request.ActivityType,
            Subject = request.Subject.Trim(),
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            ActivityDate = DateTime.SpecifyKind(request.ActivityDate, DateTimeKind.Utc),
            CreatedAt = DateTime.UtcNow,
            CreatedByUserId = createdByUserId,
            AssignedToUserId = request.AssignedToUserId
        };

        _db.CustomerActivities.Add(entity);
        await _db.SaveChangesAsync();

        await _audit.LogAsync(createdByUserId, null, "Create", "CustomerActivity", entity.Id.ToString(), true,
            new { entity.CustomerId, entity.ActivityType, entity.Subject });

        var creator = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == createdByUserId);
        var assigned = request.AssignedToUserId.HasValue
            ? await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == request.AssignedToUserId.Value)
            : null;

        return new CustomerActivityResponse
        {
            Id = entity.Id,
            CustomerId = entity.CustomerId,
            ActivityType = entity.ActivityType,
            Subject = entity.Subject,
            Description = entity.Description,
            ActivityDate = entity.ActivityDate,
            CreatedAt = entity.CreatedAt,
            CreatedByUserId = entity.CreatedByUserId,
            CreatedByUserName = creator?.FullName,
            AssignedToUserId = entity.AssignedToUserId,
            AssignedToUserName = assigned?.FullName
        };
    }

    public async Task<CustomerActivityResponse?> UpdateAsync(Guid customerId, Guid activityId, Guid currentUserId, UserRole role, UpdateCustomerActivityRequest request)
    {
        var entity = await _db.CustomerActivities
            .Include(a => a.CreatedByUser)
            .Include(a => a.AssignedToUser)
            .FirstOrDefaultAsync(a => a.Id == activityId && a.CustomerId == customerId);

        if (entity is null) return null;

        var canEdit = role == UserRole.Administrator || role == UserRole.Manager || entity.CreatedByUserId == currentUserId;
        if (!canEdit)
            throw new UnauthorizedAccessException("Not allowed to edit this activity");

        if (request.AssignedToUserId.HasValue)
        {
            var userExists = await _db.Users.AnyAsync(u => u.Id == request.AssignedToUserId.Value);
            if (!userExists)
                throw new KeyNotFoundException("Assigned user not found");
        }

        entity.ActivityType = request.ActivityType;
        entity.Subject = request.Subject.Trim();
        entity.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        entity.ActivityDate = DateTime.SpecifyKind(request.ActivityDate, DateTimeKind.Utc);
        entity.AssignedToUserId = request.AssignedToUserId;

        await _db.SaveChangesAsync();

        await _audit.LogAsync(currentUserId, null, "Update", "CustomerActivity", entity.Id.ToString(), true,
            new { entity.CustomerId, entity.ActivityType, entity.Subject });

        var creator = entity.CreatedByUser;
        var assigned = request.AssignedToUserId.HasValue
            ? await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == request.AssignedToUserId.Value)
            : null;

        return new CustomerActivityResponse
        {
            Id = entity.Id,
            CustomerId = entity.CustomerId,
            ActivityType = entity.ActivityType,
            Subject = entity.Subject,
            Description = entity.Description,
            ActivityDate = entity.ActivityDate,
            CreatedAt = entity.CreatedAt,
            CreatedByUserId = entity.CreatedByUserId,
            CreatedByUserName = creator?.FullName,
            AssignedToUserId = entity.AssignedToUserId,
            AssignedToUserName = assigned?.FullName
        };
    }
}