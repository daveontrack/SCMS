using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using SCMS.Api.DTOs;
using Xunit;

namespace SCMS.Tests;

public class TokenInvalidationTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly HttpClient _client;

    public TokenInvalidationTests(TestWebApplicationFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task PasswordChange_InvalidatesOldToken()
    {
        var adminLogin = await _client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest
        {
            Username = "admin",
            Password = "Admin@12345"
        });
        var admin = await adminLogin.Content.ReadFromJsonAsync<LoginResponse>();
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", admin!.Token);

        await _client.PostAsJsonAsync("/api/v1/users", new CreateUserRequest
        {
            FullName = "Token User",
            Username = "tokenuser",
            Password = "ValidPassword123!",
            Role = SCMS.Api.Models.UserRole.Cashier
        });

        var users = await _client.GetFromJsonAsync<List<SCMS.Api.Models.User>>("/api/v1/users");
        var u = users!.First(x => x.Username == "tokenuser");

        var userLogin = await _client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest
        {
            Username = "tokenuser",
            Password = "ValidPassword123!"
        });
        var userToken = await userLogin.Content.ReadFromJsonAsync<LoginResponse>();

        // change password using user's token
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", userToken!.Token);
        var change = await _client.PostAsJsonAsync("/api/v1/auth/change-password",
            new ChangePasswordRequest { CurrentPassword = "ValidPassword123!", NewPassword = "AnotherValid123!" });
        Assert.Equal(HttpStatusCode.NoContent, change.StatusCode);

        // old token should now be rejected
        _client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", userToken.Token);
        var oldTokenResponse = await _client.GetAsync("/api/v1/users");
        Assert.Equal(HttpStatusCode.Unauthorized, oldTokenResponse.StatusCode);

        // new login works
        var newLogin = await _client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest
        {
            Username = "tokenuser",
            Password = "AnotherValid123!"
        });
        Assert.Equal(HttpStatusCode.OK, newLogin.StatusCode);
    }
}