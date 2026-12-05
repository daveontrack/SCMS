using SCMS.Api.DTOs;
using SCMS.Api.Models;

namespace SCMS.Api.Services;

public interface ISupplierService
{
    Task<(List<Supplier> Items, int TotalCount)> GetAllAsync(
        string? search = null,
        bool? isActive = null,
        int page = 1,
        int pageSize = 20);

    Task<Supplier?> GetByIdAsync(Guid id);
    Task<Supplier> CreateAsync(CreateSupplierRequest request);
    Task<Supplier?> UpdateAsync(Guid id, UpdateSupplierRequest request);
    Task<bool> DeactivateAsync(Guid id);
}
