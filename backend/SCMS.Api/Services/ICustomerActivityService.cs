using SCMS.Api.DTOs;
using SCMS.Api.Models;

namespace SCMS.Api.Services;

public interface ICustomerActivityService
{
    Task<(List<CustomerActivityResponse> Items, int TotalCount)> GetAllAsync(
        Guid customerId, int page, int pageSize, ActivityType? type, DateTime? from, DateTime? to);
    Task<CustomerActivityResponse?> GetByIdAsync(Guid customerId, Guid activityId);
    Task<CustomerActivityResponse> CreateAsync(Guid customerId, Guid createdByUserId, CreateCustomerActivityRequest request);
    Task<CustomerActivityResponse?> UpdateAsync(Guid customerId, Guid activityId, Guid currentUserId, UserRole role, UpdateCustomerActivityRequest request);
}