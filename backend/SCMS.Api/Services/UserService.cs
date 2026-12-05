using BCrypt.Net;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using SCMS.Api.Data;
using SCMS.Api.DTOs;
using SCMS.Api.Models;
using System.Security.Claims;

namespace SCMS.Api.Services;

public class UserService : IUserService
{
    private readonly AppDbContext _db;
    private readonly IAuditService _audit;
    private readonly IHttpContextAccessor _http;

    public UserService(AppDbContext db, IAuditService audit, IHttpContextAccessor http)
    {
        _db = db;
        _audit = audit;
        _http = http;
    }

    private (Guid? userId, string? username) CurrentUser()
    {
        var u = _http.HttpContext?.User;
        var idStr = u?.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? u?.FindFirst("sub")?.Value;
        Guid? id = Guid.TryParse(idStr, out var g) ? g : null;
        return (id, u?.Identity?.Name);
    }

    public async Task<List<User>> GetAllAsync()
    {
        return await _db.Users.OrderBy(u => u.Username).ToListAsync();
    }

    public async Task<User?> GetByIdAsync(Guid id)
    {
        return await _db.Users.FindAsync(id);
    }

    public async Task<User> CreateAsync(CreateUserRequest request)
    {
        if (await _db.Users.AnyAsync(u => u.Username == request.Username))
        {
            throw new InvalidOperationException("Username already exists.");
        }

        if (!PasswordPolicy.IsValid(request.Password, out var policyError))
        {
            throw new ArgumentException(policyError);
        }

        var user = new User
        {
            FullName = request.FullName,
            Username = request.Username,
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = request.Role
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        var (uid, uname) = CurrentUser();
        await _audit.LogAsync(uid, uname, "UserCreated", "User", user.Id.ToString(), true,
            new { user.Username, user.Role, user.IsActive });

        return user;
    }

    public async Task<User?> UpdateAsync(Guid id, UpdateUserRequest request)
    {
        var user = await _db.Users.FindAsync(id);
        if (user is null)
        {
            return null;
        }

        var oldRole = user.Role;

        if (request.Email is not null)
        {
            user.Email = request.Email;
        }

        if (request.Role.HasValue)
        {
            user.Role = request.Role.Value;
        }

        user.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        var (uid, uname) = CurrentUser();
        if (request.Role.HasValue && request.Role.Value != oldRole)
        {
            await _audit.LogAsync(uid, uname, "UserRoleChanged", "User", user.Id.ToString(), true,
                new { user.Username, OldRole = oldRole, NewRole = user.Role });
        }
        else
        {
            await _audit.LogAsync(uid, uname, "UserUpdated", "User", user.Id.ToString(), true,
                new { user.Username, user.Role });
        }

        return user;
    }

    public async Task<bool> SetActiveAsync(Guid id, bool isActive)
    {
        var user = await _db.Users.FindAsync(id);
        if (user is null)
        {
            return false;
        }

        user.IsActive = isActive;
        user.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        var (uid, uname) = CurrentUser();
        await _audit.LogAsync(uid, uname, isActive ? "UserActivated" : "UserDeactivated", "User", user.Id.ToString(), true,
            new { user.Username });

        return true;
    }
}