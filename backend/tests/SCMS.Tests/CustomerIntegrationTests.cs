using System.Linq;
using System.Net;
using System.Net.Http.Json;
using SCMS.Api.DTOs;
using SCMS.Api.Models;
using Xunit;

namespace SCMS.Tests;

public class CustomerIntegrationTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;

    public CustomerIntegrationTests(TestWebApplicationFactory factory)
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
    public async Task CreateCustomer_Succeeds()
    {
        var client = await AdminClientAsync();
        var response = await client.PostAsJsonAsync("/api/v1/customers", new CreateCustomerRequest
        {
            Name = "John Doe",
            Phone = "0911000000",
            Address = "Addis Ababa",
            Notes = "VIP"
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task GetCustomer_Succeeds()
    {
        var client = await AdminClientAsync();
        var create = await client.PostAsJsonAsync("/api/v1/customers", new CreateCustomerRequest { Name = "Get Me" });
        var created = await create.Content.ReadFromJsonAsync<CustomerResponse>();
        var response = await client.GetAsync($"/api/v1/customers/{created!.Id}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task UpdateCustomer_Succeeds()
    {
        var client = await AdminClientAsync();
        var create = await client.PostAsJsonAsync("/api/v1/customers", new CreateCustomerRequest { Name = "Update Me" });
        var created = await create.Content.ReadFromJsonAsync<CustomerResponse>();
        var response = await client.PutAsJsonAsync($"/api/v1/customers/{created!.Id}", new UpdateCustomerRequest
        {
            Name = "Updated Name",
            Phone = "0922000000"
        });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var updated = await response.Content.ReadFromJsonAsync<CustomerResponse>();
        Assert.Equal("Updated Name", updated!.Name);
    }

    [Fact]
    public async Task DeactivateCustomer_Succeeds()
    {
        var client = await AdminClientAsync();
        var create = await client.PostAsJsonAsync("/api/v1/customers", new CreateCustomerRequest { Name = "Deactivate Me" });
        var created = await create.Content.ReadFromJsonAsync<CustomerResponse>();
        var response = await client.PatchAsync($"/api/v1/customers/{created!.Id}/deactivate", null);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var get = await client.GetAsync($"/api/v1/customers/{created.Id}");
        var fetched = await get.Content.ReadFromJsonAsync<CustomerResponse>();
        Assert.False(fetched!.IsActive);
    }

    [Fact]
    public async Task MissingName_Rejected()
    {
        var client = await AdminClientAsync();
        var response = await client.PostAsJsonAsync("/api/v1/customers", new CreateCustomerRequest { Name = "" });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task OptionalPhoneAndAddress_Allowed()
    {
        var client = await AdminClientAsync();
        var response = await client.PostAsJsonAsync("/api/v1/customers", new CreateCustomerRequest
        {
            Name = "No Contact"
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<CustomerResponse>();
        Assert.Null(created!.Phone);
        Assert.Null(created.Address);
    }

    [Fact]
    public async Task DuplicatePhone_Allowed()
    {
        var client = await AdminClientAsync();
        await client.PostAsJsonAsync("/api/v1/customers", new CreateCustomerRequest { Name = "Cust A", Phone = "0933000000" });
        var response = await client.PostAsJsonAsync("/api/v1/customers", new CreateCustomerRequest { Name = "Cust B", Phone = "0933000000" });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task SearchByName_Works()
    {
        var client = await AdminClientAsync();
        await client.PostAsJsonAsync("/api/v1/customers", new CreateCustomerRequest { Name = "Searchable Customer" });

        var response = await client.GetAsync("/api/v1/customers?search=Searchable");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<SearchResult>();
        Assert.True(body!.items.Count() >= 1);
    }

    [Fact]
    public async Task SearchByPhone_Works()
    {
        var client = await AdminClientAsync();
        await client.PostAsJsonAsync("/api/v1/customers", new CreateCustomerRequest { Name = "Phone Search", Phone = "0944123456" });

        var response = await client.GetAsync("/api/v1/customers?search=0944123456");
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
            await client.PostAsJsonAsync("/api/v1/customers", new CreateCustomerRequest { Name = $"PageCust {i}" });
        }

        var response = await client.GetAsync("/api/v1/customers?page=1&pageSize=2");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<SearchResult>();
        Assert.Equal(2, body!.items.Count());
    }

    [Fact]
    public async Task ActiveInactiveFilter_Works()
    {
        var client = await AdminClientAsync();
        var create = await client.PostAsJsonAsync("/api/v1/customers", new CreateCustomerRequest { Name = "Inactive Filter" });
        var created = await create.Content.ReadFromJsonAsync<CustomerResponse>();
        await client.PatchAsync($"/api/v1/customers/{created!.Id}/deactivate", null);

        var response = await client.GetAsync("/api/v1/customers?isActive=false");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<SearchResult>();
        Assert.Contains(body!.items, c => c.Id == created.Id);
    }

    [Fact]
    public async Task Cashier_CanCreateAndUpdate_ButNotDeactivate()
    {
        var client = await ClientForRoleAsync("Cashier", "cashier_cust", "Cashier@12345");
        var create = await client.PostAsJsonAsync("/api/v1/customers", new CreateCustomerRequest { Name = "Cashier Cust" });
        Assert.Equal(HttpStatusCode.Created, create.StatusCode);
        var created = await create.Content.ReadFromJsonAsync<CustomerResponse>();

        var update = await client.PutAsJsonAsync($"/api/v1/customers/{created!.Id}", new UpdateCustomerRequest { Name = "Updated by Cashier" });
        Assert.Equal(HttpStatusCode.OK, update.StatusCode);

        var deactivate = await client.PatchAsync($"/api/v1/customers/{created.Id}/deactivate", null);
        Assert.Equal(HttpStatusCode.Forbidden, deactivate.StatusCode);
    }

    [Fact]
    public async Task InventoryStaff_Forbidden()
    {
        var client = await ClientForRoleAsync("InventoryStaff", "inv_cust", "Inventory@12345");
        var response = await client.GetAsync("/api/v1/customers");
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task Manager_CanDeactivate()
    {
        var adminClient = await AdminClientAsync();
        var create = await adminClient.PostAsJsonAsync("/api/v1/customers", new CreateCustomerRequest { Name = "Mgr Deact" });
        var created = await create.Content.ReadFromJsonAsync<CustomerResponse>();

        var mgrClient = await ClientForRoleAsync("Manager", "mgr_cust", "Manager@12345");
        var response = await mgrClient.PatchAsync($"/api/v1/customers/{created!.Id}/deactivate", null);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    private class SearchResult
    {
        public IEnumerable<CustomerResponse> items { get; set; } = new List<CustomerResponse>();
        public int totalCount { get; set; }
    }
}
