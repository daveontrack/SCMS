using SCMS.Api.DTOs;

namespace SCMS.Api.Services;

public interface IAuthService
{
    Task<LoginResponse?> LoginAsync(LoginRequest request);
    Task<bool> ChangePasswordAsync(Guid userId, ChangePasswordRequest request);
}
