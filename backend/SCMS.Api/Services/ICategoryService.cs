using SCMS.Api.DTOs;
using SCMS.Api.Models;

namespace SCMS.Api.Services;

public interface ICategoryService
{
    Task<List<Category>> GetAllAsync(bool includeInactive = false);
    Task<Category?> GetByIdAsync(Guid id);
    Task<Category> CreateAsync(CreateCategoryRequest request);
    Task<Category?> UpdateAsync(Guid id, UpdateCategoryRequest request);
    Task<bool> DeactivateAsync(Guid id);
}
