using SCMS.Api.DTOs;
using SCMS.Api.Models;

namespace SCMS.Api.Services;

public interface IProductService
{
    Task<(List<Product> Items, int TotalCount)> GetAllAsync(
        string? search = null,
        Guid? categoryId = null,
        bool? isActive = null,
        int page = 1,
        int pageSize = 20);

    Task<Product?> GetByIdAsync(Guid id);
    Task<Product> CreateAsync(CreateProductRequest request);
    Task<Product?> UpdateAsync(Guid id, UpdateProductRequest request);
    Task<bool> DeactivateAsync(Guid id);
}
