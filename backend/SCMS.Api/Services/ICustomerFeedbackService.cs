using SCMS.Api.DTOs;
using SCMS.Api.Models;

namespace SCMS.Api.Services;

public interface ICustomerFeedbackService
{
    Task<(List<CustomerFeedbackResponse> Items, int TotalCount)> GetByCustomerAsync(Guid customerId, int page, int pageSize, FeedbackType? type, FeedbackStatus? status, FeedbackCategory? category, DateTime? from, DateTime? to);
    Task<CustomerFeedbackResponse?> GetByIdAsync(Guid id);
    Task<CustomerFeedbackResponse> CreateAsync(Guid customerId, Guid createdByUserId, CreateFeedbackRequest request);
    Task<CustomerFeedbackResponse?> UpdateAsync(Guid id, Guid currentUserId, UserRole role, UpdateFeedbackRequest request);
}