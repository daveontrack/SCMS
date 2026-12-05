using BCrypt.Net;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SCMS.Api.Data;
using SCMS.Api.Models;

namespace SCMS.Tests;

public class TestWebApplicationFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.UseSetting("Jwt:Key", "test-only-insecure-key-for-unit-tests-32chars!!");
        builder.UseSetting("Jwt:Issuer", "SCMS.Api");
        builder.UseSetting("Jwt:Audience", "SCMS.Client");
        builder.ConfigureServices(services =>
        {
            // Remove the real (Npgsql) DbContext registration.
            var descriptors = services.Where(d =>
                d.ServiceType == typeof(DbContextOptions<AppDbContext>) ||
                d.ServiceType == typeof(AppDbContext)).ToList();
            foreach (var d in descriptors)
            {
                services.Remove(d);
            }

            services.AddDbContext<AppDbContext>(options =>
                options.UseInMemoryDatabase("SCMSTestsDb")
                       .ConfigureWarnings(w => w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.InMemoryEventId.TransactionIgnoredWarning)));
        });
    }

    protected override IHost CreateHost(IHostBuilder builder)
    {
        var host = base.CreateHost(builder);

        using (var scope = host.Services.CreateScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Database.EnsureCreated();

            if (!db.Users.Any())
            {
                db.Users.Add(new User
                {
                    FullName = "Test Administrator",
                    Username = "admin",
                    Email = "admin@test.local",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@12345"),
                    Role = UserRole.Administrator,
                    IsActive = true
                });
                db.SaveChanges();
            }
        }

        return host;
    }
}
