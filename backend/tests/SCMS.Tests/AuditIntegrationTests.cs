using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SCMS.Api.Data;
using SCMS.Api.DTOs;
using SCMS.Api.Models;
using System.Net;
using System.Net.Http.Json;
using Xunit;

namespace SCMS.Tests;

public class AuditIntegrationTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public AuditIntegrationTests(TestWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    private int CountAudit(string action)
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        return db.AuditLogs.Count(a => a.Action == action);
    }

    [Fact]
    public async Task Login_Success_CreatesAuditLog()
    {
        var before = CountAudit("LoginSucceeded");
        var response = await _client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest
        {
            Username = "admin",
            Password = "Admin@12345"
        });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var after = CountAudit("LoginSucceeded");
        Assert.True(after > before);
    }

    [Fact]
    public async Task Login_Failure_CreatesAuditLog()
    {
        var before = CountAudit("LoginFailed");
        var response = await _client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest
        {
            Username = "admin",
            Password = "WrongPassword"
        });
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        var after = CountAudit("LoginFailed");
        Assert.True(after > before);
    }
}