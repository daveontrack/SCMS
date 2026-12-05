using Microsoft.EntityFrameworkCore;
using SCMS.Api.Data;
using SCMS.Api.DTOs;
using SCMS.Api.Models;

namespace SCMS.Api.Services;

public class FollowUpService : IFollowUpService
{
    private readonly AppDbContext _db;
    private readonly IAuditService _audit;

    public FollowUpService(AppDbContext db, IAuditService audit)
    {
        _db = db;
        _audit = audit;
    }

    public async Task<(List<FollowUpResponse> Items, int TotalCount)> GetAllAsync(int page, int pageSize, Guid? customerId, Guid? assignedToUserId, FollowUpStatus? status, FollowUpPriority? priority, DateTime? from, DateTime? to, bool? overdue)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 100) pageSize = 100;

        var q = _db.FollowUps.AsNoTracking();
        if (customerId.HasValue) q = q.Where(f => f.CustomerId == customerId.Value);
        if (assignedToUserId.HasValue) q = q.Where(f => f.AssignedToUserId == assignedToUserId.Value);
        if (status.HasValue) q = q.Where(f => f.Status == status.Value);
        if (priority.HasValue) q = q.Where(f => f.Priority == priority.Value);
        if (from.HasValue) q = q.Where(f => f.DueDate >= DateTime.SpecifyKind(from.Value.Date, DateTimeKind.Utc));
        if (to.HasValue) q = q.Where(f => f.DueDate < DateTime.SpecifyKind(to.Value.Date.AddDays(1), DateTimeKind.Utc));
        if (overdue == true) q = q.Where(f => f.Status != FollowUpStatus.Completed && f.Status != FollowUpStatus.Cancelled && f.DueDate < DateTime.UtcNow);

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(f => f.DueDate).Skip((page - 1) * pageSize).Take(pageSize)
            .Select(f => new FollowUpResponse
            {
                Id = f.Id,
                CustomerId = f.CustomerId,
                Title = f.Title,
                Description = f.Description,
                AssignedToUserId = f.AssignedToUserId,
                AssignedToUserName = f.AssignedToUser != null ? f.AssignedToUser.FullName : null,
                CreatedByUserId = f.CreatedByUserId,
                CreatedByUserName = f.CreatedByUser != null ? f.CreatedByUser.FullName : null,
                DueDate = f.DueDate,
                Priority = f.Priority,
                Status = f.Status,
                CompletionNotes = f.CompletionNotes,
                CreatedAt = f.CreatedAt,
                UpdatedAt = f.UpdatedAt,
                CompletedAt = f.CompletedAt,
                CancelledAt = f.CancelledAt
            }).ToListAsync();

        return (items, total);
    }

    public async Task<FollowUpResponse?> GetByIdAsync(Guid id)
    {
        var f = await _db.FollowUps.AsNoTracking().Include(x => x.AssignedToUser).Include(x => x.CreatedByUser).FirstOrDefaultAsync(x => x.Id == id);
        if (f is null) return null;
        return new FollowUpResponse
        {
            Id = f.Id,
            CustomerId = f.CustomerId,
            Title = f.Title,
            Description = f.Description,
            AssignedToUserId = f.AssignedToUserId,
            AssignedToUserName = f.AssignedToUser?.FullName,
            CreatedByUserId = f.CreatedByUserId,
            CreatedByUserName = f.CreatedByUser?.FullName,
            DueDate = f.DueDate,
            Priority = f.Priority,
            Status = f.Status,
            CompletionNotes = f.CompletionNotes,
            CreatedAt = f.CreatedAt,
            UpdatedAt = f.UpdatedAt,
            CompletedAt = f.CompletedAt,
            CancelledAt = f.CancelledAt
        };
    }

    public async Task<FollowUpResponse> CreateAsync(CreateFollowUpRequest request, Guid createdByUserId)
    {
        if (string.IsNullOrWhiteSpace(request.Title)) throw new ArgumentException("Title required");
        var customerExists = await _db.Customers.AnyAsync(c => c.Id == request.CustomerId);
        if (!customerExists) throw new KeyNotFoundException("Customer not found");
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == request.AssignedToUserId && u.IsActive);
        if (user is null) throw new KeyNotFoundException("Assigned user not found");

        var entity = new FollowUp
        {
            CustomerId = request.CustomerId,
            Title = request.Title.Trim(),
            Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim(),
            AssignedToUserId = request.AssignedToUserId,
            CreatedByUserId = createdByUserId,
            DueDate = DateTime.SpecifyKind(request.DueDate, DateTimeKind.Utc),
            Priority = request.Priority,
            Status = FollowUpStatus.Pending
        };

        _db.FollowUps.Add(entity);
        await _db.SaveChangesAsync();

        await _audit.LogAsync(createdByUserId, null, "FollowUpCreate", "FollowUp", entity.Id.ToString(), true, new { entity.CustomerId, entity.Title });

        return (await GetByIdAsync(entity.Id))!;
    }

    public async Task<FollowUpResponse?> UpdateAsync(Guid id, Guid currentUserId, UserRole role, UpdateFollowUpRequest request)
    {
        var entity = await _db.FollowUps.FirstOrDefaultAsync(f => f.Id == id);
        if (entity is null) return null;

        // Cashier can only update own assigned? For general update, restrict to admin/manager
        if (role != UserRole.Administrator && role != UserRole.Manager)
            throw new UnauthorizedAccessException("Not allowed");

        if (string.IsNullOrWhiteSpace(request.Title)) throw new ArgumentException("Title required");
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Id == request.AssignedToUserId && u.IsActive);
        if (user is null) throw new KeyNotFoundException("Assigned user not found");

        entity.Title = request.Title.Trim();
        entity.Description = string.IsNullOrWhiteSpace(request.Description) ? null : request.Description.Trim();
        entity.AssignedToUserId = request.AssignedToUserId;
        entity.DueDate = DateTime.SpecifyKind(request.DueDate, DateTimeKind.Utc);
        entity.Priority = request.Priority;
        entity.Status = request.Status;
        entity.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        await _audit.LogAsync(currentUserId, null, "FollowUpUpdate", "FollowUp", entity.Id.ToString(), true, new { entity.Status });

        return await GetByIdAsync(entity.Id);
    }

    public async Task<FollowUpResponse?> CompleteAsync(Guid id, Guid currentUserId, UserRole role, string? notes)
    {
        var entity = await _db.FollowUps.FirstOrDefaultAsync(f => f.Id == id);
        if (entity is null) return null;

        if (entity.Status == FollowUpStatus.Completed) return await GetByIdAsync(id); // idempotent
        if (entity.Status == FollowUpStatus.Cancelled) throw new InvalidOperationException("Cannot complete cancelled follow-up");

        // cashier can complete only own assigned
        if (role == UserRole.Cashier && entity.AssignedToUserId != currentUserId)
            throw new UnauthorizedAccessException("Not allowed");

        if (role != UserRole.Administrator && role != UserRole.Manager && role != UserRole.Cashier)
            throw new UnauthorizedAccessException("Not allowed");

        entity.Status = FollowUpStatus.Completed;
        entity.CompletionNotes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
        entity.CompletedAt = DateTime.UtcNow;
        entity.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        await _audit.LogAsync(currentUserId, null, "FollowUpComplete", "FollowUp", entity.Id.ToString(), true, new { });

        return await GetByIdAsync(entity.Id);
    }

    public async Task<FollowUpResponse?> CancelAsync(Guid id, Guid currentUserId, UserRole role)
    {
        if (role != UserRole.Administrator && role != UserRole.Manager)
            throw new UnauthorizedAccessException("Not allowed");

        var entity = await _db.FollowUps.FirstOrDefaultAsync(f => f.Id == id);
        if (entity is null) return null;
        if (entity.Status == FollowUpStatus.Cancelled) return await GetByIdAsync(id);
        if (entity.Status == FollowUpStatus.Completed) throw new InvalidOperationException("Cannot cancel completed follow-up");

        entity.Status = FollowUpStatus.Cancelled;
        entity.CancelledAt = DateTime.UtcNow;
        entity.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        await _audit.LogAsync(currentUserId, null, "FollowUpCancel", "FollowUp", entity.Id.ToString(), true, new { });

        return await GetByIdAsync(entity.Id);
    }
}