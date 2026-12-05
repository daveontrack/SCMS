using SCMS.Api.DTOs;
using SCMS.Api.Models;

namespace SCMS.Api.Services;

public interface IFollowUpService
{
    Task<(List<FollowUpResponse> Items, int TotalCount)> GetAllAsync(int page, int pageSize, Guid? customerId, Guid? assignedToUserId, FollowUpStatus? status, FollowUpPriority? priority, DateTime? from, DateTime? to, bool? overdue);
    Task<FollowUpResponse?> GetByIdAsync(Guid id);
    Task<FollowUpResponse> CreateAsync(CreateFollowUpRequest request, Guid createdByUserId);
    Task<FollowUpResponse?> UpdateAsync(Guid id, Guid currentUserId, UserRole role, UpdateFollowUpRequest request);
    Task<FollowUpResponse?> CompleteAsync(Guid id, Guid currentUserId, UserRole role, string? notes);
    Task<FollowUpResponse?> CancelAsync(Guid id, Guid currentUserId, UserRole role);
}