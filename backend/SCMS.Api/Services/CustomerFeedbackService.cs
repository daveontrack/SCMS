using Microsoft.EntityFrameworkCore;
using SCMS.Api.Data;
using SCMS.Api.DTOs;
using SCMS.Api.Models;

namespace SCMS.Api.Services;

public class CustomerFeedbackService : ICustomerFeedbackService
{
    private readonly AppDbContext _db;
    private readonly IAuditService _audit;

    public CustomerFeedbackService(AppDbContext db, IAuditService audit)
    {
        _db = db;
        _audit = audit;
    }

    public async Task<(List<CustomerFeedbackResponse> Items, int TotalCount)> GetByCustomerAsync(Guid customerId, int page, int pageSize, FeedbackType? type, FeedbackStatus? status, FeedbackCategory? category, DateTime? from, DateTime? to)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 100) pageSize = 100;

        var q = _db.CustomerFeedbacks.AsNoTracking().Where(f => f.CustomerId == customerId);
        if (type.HasValue) q = q.Where(f => f.Type == type.Value);
        if (status.HasValue) q = q.Where(f => f.Status == status.Value);
        if (category.HasValue) q = q.Where(f => f.Category == category.Value);
        if (from.HasValue) q = q.Where(f => f.CreatedAt >= DateTime.SpecifyKind(from.Value.Date, DateTimeKind.Utc));
        if (to.HasValue) q = q.Where(f => f.CreatedAt < DateTime.SpecifyKind(to.Value.Date.AddDays(1), DateTimeKind.Utc));

        var total = await q.CountAsync();
        var items = await q.OrderByDescending(f => f.CreatedAt).Skip((page - 1) * pageSize).Take(pageSize)
            .Select(f => new CustomerFeedbackResponse
            {
                Id = f.Id,
                CustomerId = f.CustomerId,
                Type = f.Type,
                Subject = f.Subject,
                Description = f.Description,
                Rating = f.Rating,
                Category = f.Category,
                Status = f.Status,
                ResolutionNotes = f.ResolutionNotes,
                AssignedToUserId = f.AssignedToUserId,
                AssignedToUserName = f.AssignedToUser != null ? f.AssignedToUser.FullName : null,
                CreatedByUserId = f.CreatedByUserId,
                CreatedByUserName = f.CreatedByUser != null ? f.CreatedByUser.FullName : null,
                CreatedAt = f.CreatedAt,
                UpdatedAt = f.UpdatedAt,
                ResolvedAt = f.ResolvedAt
            }).ToListAsync();

        return (items, total);
    }

    public async Task<CustomerFeedbackResponse?> GetByIdAsync(Guid id)
    {
        var f = await _db.CustomerFeedbacks.AsNoTracking()
            .Include(x => x.AssignedToUser).Include(x => x.CreatedByUser)
            .FirstOrDefaultAsync(x => x.Id == id);
        if (f is null) return null;
        return new CustomerFeedbackResponse
        {
            Id = f.Id,
            CustomerId = f.CustomerId,
            Type = f.Type,
            Subject = f.Subject,
            Description = f.Description,
            Rating = f.Rating,
            Category = f.Category,
            Status = f.Status,
            ResolutionNotes = f.ResolutionNotes,
            AssignedToUserId = f.AssignedToUserId,
            AssignedToUserName = f.AssignedToUser?.FullName,
            CreatedByUserId = f.CreatedByUserId,
            CreatedByUserName = f.CreatedByUser?.FullName,
            CreatedAt = f.CreatedAt,
            UpdatedAt = f.UpdatedAt,
            ResolvedAt = f.ResolvedAt
        };
    }

    public async Task<CustomerFeedbackResponse> CreateAsync(Guid customerId, Guid createdByUserId, CreateFeedbackRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Subject)) throw new ArgumentException("Subject required");
        if (string.IsNullOrWhiteSpace(request.Description)) throw new ArgumentException("Description required");
        if (request.Rating.HasValue && (request.Rating.Value < 1 || request.Rating.Value > 5)) throw new ArgumentException("Rating must be 1-5");

        var customerExists = await _db.Customers.AnyAsync(c => c.Id == customerId);
        if (!customerExists) throw new KeyNotFoundException("Customer not found");

        if (request.AssignedToUserId.HasValue)
        {
            var u = await _db.Users.AnyAsync(x => x.Id == request.AssignedToUserId.Value && x.IsActive);
            if (!u) throw new KeyNotFoundException("Assigned user not found");
        }

        var entity = new CustomerFeedback
        {
            CustomerId = customerId,
            Type = request.Type,
            Subject = request.Subject.Trim(),
            Description = request.Description.Trim(),
            Rating = request.Rating,
            Category = request.Category,
            AssignedToUserId = request.AssignedToUserId,
            CreatedByUserId = createdByUserId,
            Status = FeedbackStatus.Open
        };

        _db.CustomerFeedbacks.Add(entity);
        await _db.SaveChangesAsync();

        await _audit.LogAsync(createdByUserId, null, "FeedbackCreate", "CustomerFeedback", entity.Id.ToString(), true, new { entity.CustomerId, entity.Type, entity.Subject });

        return (await GetByIdAsync(entity.Id))!;
    }

    public async Task<CustomerFeedbackResponse?> UpdateAsync(Guid id, Guid currentUserId, UserRole role, UpdateFeedbackRequest request)
    {
        if (role != UserRole.Administrator && role != UserRole.Manager)
            throw new UnauthorizedAccessException("Not allowed");

        var entity = await _db.CustomerFeedbacks.FirstOrDefaultAsync(f => f.Id == id);
        if (entity is null) return null;

        if (request.Rating.HasValue && (request.Rating.Value < 1 || request.Rating.Value > 5)) throw new ArgumentException("Rating must be 1-5");

        if (request.AssignedToUserId.HasValue)
        {
            var u = await _db.Users.AnyAsync(x => x.Id == request.AssignedToUserId.Value && x.IsActive);
            if (!u) throw new KeyNotFoundException("Assigned user not found");
        }

        entity.Type = request.Type;
        entity.Subject = request.Subject.Trim();
        entity.Description = request.Description.Trim();
        entity.Rating = request.Rating;
        entity.Category = request.Category;
        entity.Status = request.Status;
        entity.ResolutionNotes = string.IsNullOrWhiteSpace(request.ResolutionNotes) ? null : request.ResolutionNotes.Trim();
        entity.AssignedToUserId = request.AssignedToUserId;
        entity.UpdatedAt = DateTime.UtcNow;
        if (request.Status == FeedbackStatus.Resolved || request.Status == FeedbackStatus.Closed)
        {
            if (entity.ResolvedAt is null) entity.ResolvedAt = DateTime.UtcNow;
        }
        else
        {
            entity.ResolvedAt = null;
        }

        await _db.SaveChangesAsync();

        await _audit.LogAsync(currentUserId, null, "FeedbackUpdate", "CustomerFeedback", entity.Id.ToString(), true, new { entity.Status });

        return await GetByIdAsync(entity.Id);
    }
}