using SCMS.Api.DTOs;
using SCMS.Api.Models;

namespace SCMS.Api.Services;

public interface IDiscountService
{
    Task<(List<DiscountResponse> Items, int TotalCount)> GetAllAsync(int page, int pageSize, bool? active);
    Task<DiscountResponse?> GetByIdAsync(Guid id);
    Task<DiscountResponse> CreateAsync(CreateDiscountRequest request, Guid createdByUserId);
    Task<DiscountResponse?> UpdateAsync(Guid id, UpdateDiscountRequest request, Guid updatedByUserId);
    Task<Discount?> GetActiveValidAsync(Guid id, DateTime now);
}