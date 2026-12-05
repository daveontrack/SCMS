using SCMS.Api.DTOs;
using SCMS.Api.Models;

namespace SCMS.Api.Services;

public interface IUserService
{
    Task<List<User>> GetAllAsync();
    Task<User?> GetByIdAsync(Guid id);
    Task<User> CreateAsync(CreateUserRequest request);
    Task<User?> UpdateAsync(Guid id, UpdateUserRequest request);
    Task<bool> SetActiveAsync(Guid id, bool isActive);
}
