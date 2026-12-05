using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SCMS.Api.DTOs;
using Xunit;

namespace SCMS.Tests;

public class RateLimitingTests
{
    private class LowLimitFactory : WebApplicationFactory<Program>
    {
        protected override void ConfigureWebHost(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
            builder.UseSetting("Jwt:Key", "test-only-insecure-key-for-unit-tests-32chars!!");
            builder.UseSetting("Jwt:Issuer", "SCMS.Api");
            builder.UseSetting("Jwt:Audience", "SCMS.Client");
            builder.UseSetting("RateLimit:Login:PermitLimit", "2");
            builder.ConfigureServices(services =>
            {
                var descriptors = services.Where(d =>
                    d.ServiceType == typeof(Microsoft.EntityFrameworkCore.DbContextOptions<SCMS.Api.Data.AppDbContext>) ||
                    d.ServiceType == typeof(SCMS.Api.Data.AppDbContext)).ToList();
                foreach (var d in descriptors) services.Remove(d);
                services.AddDbContext<SCMS.Api.Data.AppDbContext>(options =>
                    options.UseInMemoryDatabase("RateLimitTestsDb")
                           .ConfigureWarnings(w => w.Ignore(Microsoft.EntityFrameworkCore.Diagnostics.InMemoryEventId.TransactionIgnoredWarning)));
            });
        }

        protected override Microsoft.Extensions.Hosting.IHost CreateHost(Microsoft.Extensions.Hosting.IHostBuilder builder)
        {
            var host = base.CreateHost(builder);
            using (var scope = host.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<SCMS.Api.Data.AppDbContext>();
                db.Database.EnsureCreated();
                if (!db.Users.Any())
                {
                    db.Users.Add(new SCMS.Api.Models.User
                    {
                        FullName = "Test Administrator",
                        Username = "admin",
                        Email = "admin@test.local",
                        PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@12345"),
                        Role = SCMS.Api.Models.UserRole.Administrator,
                        IsActive = true
                    });
                    db.SaveChanges();
                }
            }
            return host;
        }
    }

    [Fact]
    public async Task Login_RateLimit_Returns429()
    {
        using var factory = new LowLimitFactory();
        var client = factory.CreateClient();

        for (int i = 0; i < 2; i++)
        {
            var r = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest
            {
                Username = "admin",
                Password = "WrongPassword"
            });
            Assert.True(r.StatusCode == HttpStatusCode.Unauthorized || r.StatusCode == HttpStatusCode.OK);
        }

        var limited = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest
        {
            Username = "admin",
            Password = "WrongPassword"
        });
        Assert.Equal(HttpStatusCode.TooManyRequests, limited.StatusCode);
    }
}