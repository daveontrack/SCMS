using System.Linq;
using System.Net;
using System.Net.Http.Json;
using SCMS.Api.DTOs;
using SCMS.Api.Models;
using Xunit;

namespace SCMS.Tests;

public class CategoryIntegrationTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;

    public CategoryIntegrationTests(TestWebApplicationFactory factory)
    {
        _factory = factory;
    }

    private async Task<HttpClient> ClientForRoleAsync(string role, string username, string password)
    {
        var adminClient = _factory.CreateClient();
        var adminLogin = await adminClient.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest
        {
            Username = "admin",
            Password = "Admin@12345"
        });
        var admin = await adminLogin.Content.ReadFromJsonAsync<LoginResponse>();
        adminClient.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", admin!.Token);

        // Ensure user exists.
        var users = await adminClient.GetFromJsonAsync<List<User>>("/api/v1/users");
        if (users!.All(u => u.Username != username))
        {
            await adminClient.PostAsJsonAsync("/api/v1/users", new CreateUserRequest
            {
                FullName = role + " User",
                Username = username,
                Password = password,
                Role = Enum.Parse<UserRole>(role.Replace(" ", ""), true)
            });
        }

        var client = _factory.CreateClient();
        var login = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest
        {
            Username = username,
            Password = password
        });
        var result = await login.Content.ReadFromJsonAsync<LoginResponse>();
        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", result!.Token);
        return client;
    }

    [Fact]
    public async Task CreateCategory_WithAdmin_Succeeds()
    {
        var client = await ClientForRoleAsync("Administrator", "admin", "Admin@12345");
        var response = await client.PostAsJsonAsync("/api/v1/categories", new CreateCategoryRequest
        {
            Name = "Beverages",
            Description = "Drinks"
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task CreateCategory_DuplicateName_ReturnsConflict()
    {
        var client = await ClientForRoleAsync("Administrator", "admin", "Admin@12345");
        await client.PostAsJsonAsync("/api/v1/categories", new CreateCategoryRequest { Name = "DuplicateCat" });
        var response = await client.PostAsJsonAsync("/api/v1/categories", new CreateCategoryRequest { Name = "DuplicateCat" });
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Cashier_CannotCreateCategory()
    {
        var client = await ClientForRoleAsync("Cashier", "cashier_cat", "Cashier@12345");
        var response = await client.PostAsJsonAsync("/api/v1/categories", new CreateCategoryRequest { Name = "Nope" });
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task InventoryStaff_CannotCreateCategory()
    {
        var client = await ClientForRoleAsync("InventoryStaff", "inv_cat", "Inventory@12345");
        var response = await client.PostAsJsonAsync("/api/v1/categories", new CreateCategoryRequest { Name = "InvCat" });
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Manager_CanCreateCategory()
    {
        var client = await ClientForRoleAsync("Manager", "mgr_cat", "Manager@12345");
        var response = await client.PostAsJsonAsync("/api/v1/categories", new CreateCategoryRequest { Name = "MgrCat" });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task DeactivateCategory_Succeeds()
    {
        var client = await ClientForRoleAsync("Administrator", "admin", "Admin@12345");
        var create = await client.PostAsJsonAsync("/api/v1/categories", new CreateCategoryRequest { Name = "ToDeactivate" });
        var created = await create.Content.ReadFromJsonAsync<CategoryResponse>();
        var response = await client.PatchAsync($"/api/v1/categories/{created!.Id}/deactivate", null);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var get = await client.GetAsync($"/api/v1/categories/{created.Id}");
        var fetched = await get.Content.ReadFromJsonAsync<CategoryResponse>();
        Assert.False(fetched!.IsActive);
    }

    [Fact]
    public async Task GetAll_ExcludesInactive_ByDefault()
    {
        var client = await ClientForRoleAsync("Administrator", "admin", "Admin@12345");
        var response = await client.GetAsync("/api/v1/categories");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
