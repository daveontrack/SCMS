using System.Linq;
using System.Net;
using System.Net.Http.Json;
using SCMS.Api.DTOs;
using SCMS.Api.Models;
using Xunit;

namespace SCMS.Tests;

public class SupplierIntegrationTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;

    public SupplierIntegrationTests(TestWebApplicationFactory factory)
    {
        _factory = factory;
    }

    private async Task<HttpClient> AdminClientAsync()
    {
        var client = _factory.CreateClient();
        var login = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest
        {
            Username = "admin",
            Password = "Admin@12345"
        });
        var result = await login.Content.ReadFromJsonAsync<LoginResponse>();
        client.DefaultRequestHeaders.Authorization =
            new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", result!.Token);
        return client;
    }

    private async Task<HttpClient> ClientForRoleAsync(string role, string username, string password)
    {
        var adminClient = await AdminClientAsync();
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
    public async Task CreateAndRetrieve_Succeeds()
    {
        var client = await AdminClientAsync();
        var create = await client.PostAsJsonAsync("/api/v1/suppliers", new CreateSupplierRequest
        {
            Name = "Acme Supplies",
            ContactPerson = "John",
            Phone = "0955000000",
            Email = "acme@test.com",
            Address = "Addis Ababa",
            Notes = "Preferred"
        });
        Assert.Equal(HttpStatusCode.Created, create.StatusCode);
        var created = await create.Content.ReadFromJsonAsync<SupplierResponse>();

        var get = await client.GetAsync($"/api/v1/suppliers/{created!.Id}");
        Assert.Equal(HttpStatusCode.OK, get.StatusCode);
    }

    [Fact]
    public async Task UpdateAndDeactivate_Succeeds()
    {
        var client = await AdminClientAsync();
        var create = await client.PostAsJsonAsync("/api/v1/suppliers", new CreateSupplierRequest { Name = "Upd Supp" });
        var created = await create.Content.ReadFromJsonAsync<SupplierResponse>();

        var update = await client.PutAsJsonAsync($"/api/v1/suppliers/{created!.Id}", new UpdateSupplierRequest
        {
            Name = "Updated Supp",
            Phone = "0966000000"
        });
        Assert.Equal(HttpStatusCode.OK, update.StatusCode);

        var deactivate = await client.PatchAsync($"/api/v1/suppliers/{created.Id}/deactivate", null);
        Assert.Equal(HttpStatusCode.NoContent, deactivate.StatusCode);
    }

    [Fact]
    public async Task DuplicateName_Rejected()
    {
        var client = await AdminClientAsync();
        await client.PostAsJsonAsync("/api/v1/suppliers", new CreateSupplierRequest { Name = "DupSupp" });
        var response = await client.PostAsJsonAsync("/api/v1/suppliers", new CreateSupplierRequest { Name = "DupSupp" });
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task RequiredName_Missing_Rejected()
    {
        var client = await AdminClientAsync();
        var response = await client.PostAsJsonAsync("/api/v1/suppliers", new CreateSupplierRequest { Name = "" });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task OptionalContactFields_Allowed()
    {
        var client = await AdminClientAsync();
        var response = await client.PostAsJsonAsync("/api/v1/suppliers", new CreateSupplierRequest { Name = "Minimal Supp" });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<SupplierResponse>();
        Assert.Null(created!.ContactPerson);
        Assert.Null(created.Phone);
        Assert.Null(created.Email);
    }

    [Fact]
    public async Task InvalidEmail_Rejected()
    {
        var client = await AdminClientAsync();
        var response = await client.PostAsJsonAsync("/api/v1/suppliers", new CreateSupplierRequest
        {
            Name = "Bad Email Supp",
            Email = "not-an-email"
        });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task SearchByName_Works()
    {
        var client = await AdminClientAsync();
        await client.PostAsJsonAsync("/api/v1/suppliers", new CreateSupplierRequest { Name = "Searchable Supplier" });

        var response = await client.GetAsync("/api/v1/suppliers?search=Searchable");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<SearchResult>();
        Assert.True(body!.items.Count() >= 1);
    }

    [Fact]
    public async Task SearchByContactPerson_Works()
    {
        var client = await AdminClientAsync();
        await client.PostAsJsonAsync("/api/v1/suppliers", new CreateSupplierRequest
        {
            Name = "Contact Supp",
            ContactPerson = "UniqueContact"
        });

        var response = await client.GetAsync("/api/v1/suppliers?search=UniqueContact");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<SearchResult>();
        Assert.True(body!.items.Count() >= 1);
    }

    [Fact]
    public async Task SearchByPhone_Works()
    {
        var client = await AdminClientAsync();
        await client.PostAsJsonAsync("/api/v1/suppliers", new CreateSupplierRequest
        {
            Name = "Phone Supp",
            Phone = "0977123456"
        });

        var response = await client.GetAsync("/api/v1/suppliers?search=0977123456");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<SearchResult>();
        Assert.True(body!.items.Count() >= 1);
    }

    [Fact]
    public async Task SearchByEmail_Works()
    {
        var client = await AdminClientAsync();
        await client.PostAsJsonAsync("/api/v1/suppliers", new CreateSupplierRequest
        {
            Name = "Email Supp",
            Email = "unique-supp@test.com"
        });

        var response = await client.GetAsync("/api/v1/suppliers?search=unique-supp@test.com");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<SearchResult>();
        Assert.True(body!.items.Count() >= 1);
    }

    [Fact]
    public async Task Pagination_Works()
    {
        var client = await AdminClientAsync();
        for (int i = 0; i < 5; i++)
        {
            await client.PostAsJsonAsync("/api/v1/suppliers", new CreateSupplierRequest { Name = $"PageSupp {i}" });
        }

        var response = await client.GetAsync("/api/v1/suppliers?page=1&pageSize=2");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<SearchResult>();
        Assert.Equal(2, body!.items.Count());
    }

    [Fact]
    public async Task ActiveInactiveFilter_Works()
    {
        var client = await AdminClientAsync();
        var create = await client.PostAsJsonAsync("/api/v1/suppliers", new CreateSupplierRequest { Name = "Inactive Supp" });
        var created = await create.Content.ReadFromJsonAsync<SupplierResponse>();
        await client.PatchAsync($"/api/v1/suppliers/{created!.Id}/deactivate", null);

        var response = await client.GetAsync("/api/v1/suppliers?isActive=false");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<SearchResult>();
        Assert.Contains(body!.items, s => s.Id == created.Id);
    }

    [Fact]
    public async Task InventoryStaff_CannotManage()
    {
        var client = await ClientForRoleAsync("InventoryStaff", "inv_supp", "Inventory@12345");
        var create = await client.PostAsJsonAsync("/api/v1/suppliers", new CreateSupplierRequest { Name = "Inv Supp" });
        Assert.Equal(HttpStatusCode.Forbidden, create.StatusCode);
    }

    [Fact]
    public async Task Manager_CanManage()
    {
        var client = await ClientForRoleAsync("Manager", "mgr_supp", "Manager@12345");
        var create = await client.PostAsJsonAsync("/api/v1/suppliers", new CreateSupplierRequest { Name = "Mgr Supp" });
        Assert.Equal(HttpStatusCode.Created, create.StatusCode);
    }

    [Fact]
    public async Task Cashier_Forbidden()
    {
        var client = await ClientForRoleAsync("Cashier", "cash_supp", "Cashier@12345");
        var response = await client.GetAsync("/api/v1/suppliers");
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    private class SearchResult
    {
        public IEnumerable<SupplierResponse> items { get; set; } = new List<SupplierResponse>();
        public int totalCount { get; set; }
    }
}
