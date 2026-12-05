using SCMS.Api.DTOs;
using SCMS.Api.Models;

namespace SCMS.Api.Services;

public interface ICustomerService
{
    Task<(List<Customer> Items, int TotalCount)> GetAllAsync(
        string? search = null,
        bool? isActive = null,
        int page = 1,
        int pageSize = 20);

    Task<Customer?> GetByIdAsync(Guid id);
    Task<Customer> CreateAsync(CreateCustomerRequest request);
    Task<Customer?> UpdateAsync(Guid id, UpdateCustomerRequest request);
    Task<bool> DeactivateAsync(Guid id);
    Task<bool> IsPhoneDuplicateAsync(string? phone, Guid? excludeId = null);
}
