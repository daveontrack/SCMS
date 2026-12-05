using System.Linq;
using System.Net;
using System.Net.Http.Json;
using SCMS.Api.DTOs;
using Xunit;

namespace SCMS.Tests;

public class AuthIntegrationTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly HttpClient _client;

    public AuthIntegrationTests(TestWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Health_Endpoint_ReturnsOk()
    {
        var response = await _client.GetAsync("/api/health");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Login_WithValidCredentials_ReturnsToken()
    {
        var response = await _client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest
        {
            Username = "admin",
            Password = "Admin@12345"
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var result = await response.Content.ReadFromJsonAsync<LoginResponse>();
        Assert.NotNull(result);
        Assert.False(string.IsNullOrWhiteSpace(result!.Token));
    }

    [Fact]
    public async Task Login_WithInvalidCredentials_ReturnsUnauthorized()
    {
        var response = await _client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest
        {
            Username = "admin",
            Password = "WrongPassword"
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ProtectedEndpoint_WithoutToken_ReturnsUnauthorized()
    {
        _client.DefaultRequestHeaders.Authorization = null;
        var response = await _client.GetAsync("/api/v1/users");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task ProtectedEndpoint_WithAdminToken_ReturnsOk()
    {
        var loginResponse = await _client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest
        {
            Username = "admin",
            Password = "Admin@12345"
        });
        var login = await loginResponse.Content.ReadFromJsonAsync<LoginResponse>();

        _client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", login!.Token);

        var response = await _client.GetAsync("/api/v1/users");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task InactiveUser_CannotLogin()
    {
        // Login as admin to create and deactivate a cashier.
        var adminLogin = await _client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest
        {
            Username = "admin",
            Password = "Admin@12345"
        });
        var admin = await adminLogin.Content.ReadFromJsonAsync<LoginResponse>();
        _client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", admin!.Token);

        await _client.PostAsJsonAsync("/api/v1/users", new CreateUserRequest
        {
            FullName = "Cashier User",
            Username = "cashier1",
            Password = "Cashier@12345",
            Role = SCMS.Api.Models.UserRole.Cashier
        });

        // Find the created user id.
        var users = await _client.GetFromJsonAsync<List<SCMS.Api.Models.User>>("/api/v1/users");
        var cashier = users!.First(u => u.Username == "cashier1");
        await _client.PatchAsync($"/api/v1/users/{cashier.Id}/deactivate", null);

        // Attempt login as deactivated cashier.
        _client.DefaultRequestHeaders.Authorization = null;
        var response = await _client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest
        {
            Username = "cashier1",
            Password = "Cashier@12345"
        });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Cashier_CannotAccessAdminEndpoint()
    {
        var adminLogin = await _client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest
        {
            Username = "admin",
            Password = "Admin@12345"
        });
        var admin = await adminLogin.Content.ReadFromJsonAsync<LoginResponse>();
        _client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", admin!.Token);

        await _client.PostAsJsonAsync("/api/v1/users", new CreateUserRequest
        {
            FullName = "Cashier Two",
            Username = "cashier2",
            Password = "Cashier@12345",
            Role = SCMS.Api.Models.UserRole.Cashier
        });

        var cashierLogin = await _client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest
        {
            Username = "cashier2",
            Password = "Cashier@12345"
        });
        var cashier = await cashierLogin.Content.ReadFromJsonAsync<LoginResponse>();
        _client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", cashier!.Token);

        var response = await _client.GetAsync("/api/v1/users");
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }
}
