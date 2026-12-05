using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using SCMS.Api.DTOs;
using Xunit;

namespace SCMS.Tests;

public class SecurityIntegrationTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly HttpClient _client;

    public SecurityIntegrationTests(TestWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task InvalidJwt_IsRejected()
    {
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", "not-a-valid-token");
        var response = await _client.GetAsync("/api/v1/users");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task WeakPassword_UserCreation_Rejected()
    {
        var adminLogin = await _client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest
        {
            Username = "admin",
            Password = "Admin@12345"
        });
        var admin = await adminLogin.Content.ReadFromJsonAsync<LoginResponse>();
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", admin!.Token);

        var response = await _client.PostAsJsonAsync("/api/v1/users", new CreateUserRequest
        {
            FullName = "Weak User",
            Username = "weakuser",
            Password = "weak",
            Role = SCMS.Api.Models.UserRole.Cashier
        });

        Assert.True(response.StatusCode == HttpStatusCode.BadRequest || response.StatusCode == HttpStatusCode.UnprocessableEntity);
    }
}