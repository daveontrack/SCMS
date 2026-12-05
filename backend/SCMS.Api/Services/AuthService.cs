using BCrypt.Net;
using Microsoft.EntityFrameworkCore;
using SCMS.Api.Data;
using SCMS.Api.DTOs;

namespace SCMS.Api.Services;

public class AuthService : IAuthService
{
    private readonly AppDbContext _db;
    private readonly IJwtTokenService _jwt;
    private readonly IAuditService _audit;

    public AuthService(AppDbContext db, IJwtTokenService jwt, IAuditService audit)
    {
        _db = db;
        _jwt = jwt;
        _audit = audit;
    }

    public async Task<LoginResponse?> LoginAsync(LoginRequest request)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == request.Username);

        if (user is null || !user.IsActive)
        {
            await _audit.LogAsync(null, request.Username, "LoginFailed", "User", null, false,
                new { Reason = "InvalidCredentialsOrInactive" });
            return null;
        }

        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            await _audit.LogAsync(user.Id, user.Username, "LoginFailed", "User", user.Id.ToString(), false,
                new { Reason = "InvalidPassword" });
            return null;
        }

        var (token, expiresAt) = _jwt.CreateToken(user);

        await _audit.LogAsync(user.Id, user.Username, "LoginSucceeded", "User", user.Id.ToString(), true);

        return new LoginResponse
        {
            Token = token,
            ExpiresAt = expiresAt,
            User = new UserInfo
            {
                Id = user.Id,
                FullName = user.FullName,
                Username = user.Username,
                Email = user.Email,
                Role = user.Role
            }
        };
    }

    public async Task<bool> ChangePasswordAsync(Guid userId, ChangePasswordRequest request)
    {
        var user = await _db.Users.FindAsync(userId);
        if (user is null || !user.IsActive)
        {
            return false;
        }

        if (!BCrypt.Net.BCrypt.Verify(request.CurrentPassword, user.PasswordHash))
        {
            await _audit.LogAsync(user.Id, user.Username, "LoginFailed", "User", user.Id.ToString(), false,
                new { Reason = "InvalidCurrentPassword", Action = "ChangePassword" });
            return false;
        }

        if (!PasswordPolicy.IsValid(request.NewPassword, out _))
        {
            return false;
        }

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
        user.TokenVersion += 1;
        user.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        await _audit.LogAsync(user.Id, user.Username, "PasswordChanged", "User", user.Id.ToString(), true);
        return true;
    }
}