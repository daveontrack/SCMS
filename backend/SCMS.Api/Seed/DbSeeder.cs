using BCrypt.Net;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SCMS.Api.Data;
using SCMS.Api.Models;

namespace SCMS.Api.Seed;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db, IConfiguration configuration, ILogger logger)
    {
        if (await db.Users.AnyAsync(u => u.Role == UserRole.Administrator))
        {
            return;
        }

        var username = configuration["SeedAdmin:Username"] ?? "admin";
        var password = configuration["SeedAdmin:Password"];
        var email = configuration["SeedAdmin:Email"];

        if (string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "SeedAdmin:Password is required to seed the initial Administrator. Set it via configuration or user-secrets.");
        }

        if (password.Length < 12)
        {
            logger.LogWarning("SeedAdmin password is shorter than 12 characters. Consider using a stronger password.");
        }

        var fullName = configuration["SeedAdmin:FullName"] ?? "System Administrator";

        var admin = new User
        {
            FullName = fullName,
            Username = username,
            Email = string.IsNullOrWhiteSpace(email) ? null : email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
            Role = UserRole.Administrator,
            IsActive = true
        };

        db.Users.Add(admin);
        await db.SaveChangesAsync();
        logger.LogInformation("Seeded Administrator user '{Username}'.", username);
    }
}