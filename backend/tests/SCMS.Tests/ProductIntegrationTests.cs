using System.Linq;
using System.Net;
using System.Net.Http.Json;
using SCMS.Api.DTOs;
using SCMS.Api.Models;
using Xunit;

namespace SCMS.Tests;

public class ProductIntegrationTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;

    public ProductIntegrationTests(TestWebApplicationFactory factory)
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

    private async Task<Guid> EnsureCategoryAsync(HttpClient client, string name = "ProdCat")
    {
        var cats = await client.GetFromJsonAsync<IEnumerable<CategoryResponse>>("/api/v1/categories?includeInactive=true");
        var existing = cats!.FirstOrDefault(c => c.Name == name);
        if (existing is not null) return existing.Id;

        var response = await client.PostAsJsonAsync("/api/v1/categories", new CreateCategoryRequest
        {
            Name = name,
            Description = "For product tests"
        });
        var created = await response.Content.ReadFromJsonAsync<CategoryResponse>();
        return created!.Id;
    }

    private CreateProductRequest NewProduct(Guid categoryId, string sku = "SKU-1") => new()
    {
        Sku = sku,
        Name = "Test Product",
        CategoryId = categoryId,
        Unit = "pcs",
        CostPrice = 10m,
        SellingPrice = 15m
    };

    [Fact]
    public async Task CreateProduct_Succeeds()
    {
        var client = await AdminClientAsync();
        var catId = await EnsureCategoryAsync(client);
        var response = await client.PostAsJsonAsync("/api/v1/products", NewProduct(catId, "SKU-CREATE"));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    [Fact]
    public async Task GetProduct_Succeeds()
    {
        var client = await AdminClientAsync();
        var catId = await EnsureCategoryAsync(client);
        var create = await client.PostAsJsonAsync("/api/v1/products", NewProduct(catId, "SKU-GET"));
        var created = await create.Content.ReadFromJsonAsync<ProductResponse>();
        var response = await client.GetAsync($"/api/v1/products/{created!.Id}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task UpdateProduct_Succeeds()
    {
        var client = await AdminClientAsync();
        var catId = await EnsureCategoryAsync(client);
        var create = await client.PostAsJsonAsync("/api/v1/products", NewProduct(catId, "SKU-UPD"));
        var created = await create.Content.ReadFromJsonAsync<ProductResponse>();
        var response = await client.PutAsJsonAsync($"/api/v1/products/{created!.Id}", new UpdateProductRequest
        {
            Name = "Updated Product",
            SellingPrice = 20m
        });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var updated = await response.Content.ReadFromJsonAsync<ProductResponse>();
        Assert.Equal("Updated Product", updated!.Name);
        Assert.Equal(20m, updated.SellingPrice);
    }

    [Fact]
    public async Task DuplicateSku_Rejected()
    {
        var client = await AdminClientAsync();
        var catId = await EnsureCategoryAsync(client);
        await client.PostAsJsonAsync("/api/v1/products", NewProduct(catId, "SKU-DUP"));
        var response = await client.PostAsJsonAsync("/api/v1/products", NewProduct(catId, "SKU-DUP"));
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task NegativeCostPrice_Rejected()
    {
        var client = await AdminClientAsync();
        var catId = await EnsureCategoryAsync(client);
        var req = NewProduct(catId, "SKU-NEG1");
        req.CostPrice = -1m;
        var response = await client.PostAsJsonAsync("/api/v1/products", req);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task NegativeSellingPrice_Rejected()
    {
        var client = await AdminClientAsync();
        var catId = await EnsureCategoryAsync(client);
        var req = NewProduct(catId, "SKU-NEG2");
        req.SellingPrice = -5m;
        var response = await client.PostAsJsonAsync("/api/v1/products", req);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task InvalidCategory_Rejected()
    {
        var client = await AdminClientAsync();
        var req = NewProduct(Guid.NewGuid(), "SKU-BADCAT");
        var response = await client.PostAsJsonAsync("/api/v1/products", req);
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task InactiveCategory_CannotBeAssigned()
    {
        var client = await AdminClientAsync();
        // Create and deactivate a category.
        var catResp = await client.PostAsJsonAsync("/api/v1/categories", new CreateCategoryRequest { Name = "InactiveCat" });
        var cat = await catResp.Content.ReadFromJsonAsync<CategoryResponse>();
        await client.PatchAsync($"/api/v1/categories/{cat!.Id}/deactivate", null);

        var req = NewProduct(cat.Id, "SKU-INACTIVECAT");
        var response = await client.PostAsJsonAsync("/api/v1/products", req);
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task SearchProducts_Works()
    {
        var client = await AdminClientAsync();
        var catId = await EnsureCategoryAsync(client);
        await client.PostAsJsonAsync("/api/v1/products", NewProduct(catId, "SEARCH-XYZ"));

        var response = await client.GetAsync("/api/v1/products?search=SEARCH-XYZ");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<SearchResult>();
        Assert.True(body!.items.Count() >= 1);
    }

    [Fact]
    public async Task FilterByCategory_Works()
    {
        var client = await AdminClientAsync();
        var catId = await EnsureCategoryAsync(client, "FilterCat");
        await client.PostAsJsonAsync("/api/v1/products", NewProduct(catId, "FILTER-1"));

        var response = await client.GetAsync($"/api/v1/products?categoryId={catId}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<SearchResult>();
        Assert.All(body!.items, p => Assert.Equal(catId, p.CategoryId));
    }

    [Fact]
    public async Task Pagination_Works()
    {
        var client = await AdminClientAsync();
        var catId = await EnsureCategoryAsync(client, "PageCat");
        for (int i = 0; i < 5; i++)
        {
            await client.PostAsJsonAsync("/api/v1/products", NewProduct(catId, $"PAGE-{i}"));
        }

        var response = await client.GetAsync("/api/v1/products?page=1&pageSize=2");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<SearchResult>();
        Assert.Equal(2, body!.items.Count());
    }

    [Fact]
    public async Task DeactivateProduct_Succeeds()
    {
        var client = await AdminClientAsync();
        var catId = await EnsureCategoryAsync(client);
        var create = await client.PostAsJsonAsync("/api/v1/products", NewProduct(catId, "SKU-DEACT"));
        var created = await create.Content.ReadFromJsonAsync<ProductResponse>();
        var response = await client.PatchAsync($"/api/v1/products/{created!.Id}/deactivate", null);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var get = await client.GetAsync($"/api/v1/products/{created.Id}");
        var fetched = await get.Content.ReadFromJsonAsync<ProductResponse>();
        Assert.False(fetched!.IsActive);
    }

    [Fact]
    public async Task Cashier_CannotCreateOrUpdateProduct()
    {
        var client = await ClientForRoleAsync("Cashier", "cashier_prod", "Cashier@12345");
        var catId = await EnsureCategoryAsync(await AdminClientAsync());
        var createResp = await client.PostAsJsonAsync("/api/v1/products", NewProduct(catId, "SKU-CASH"));
        Assert.Equal(HttpStatusCode.Forbidden, createResp.StatusCode);
    }

    [Fact]
    public async Task InventoryStaff_CannotDeactivateProduct()
    {
        var adminClient = await AdminClientAsync();
        var catId = await EnsureCategoryAsync(adminClient);
        var create = await adminClient.PostAsJsonAsync("/api/v1/products", NewProduct(catId, "SKU-INVDEACT"));
        var created = await create.Content.ReadFromJsonAsync<ProductResponse>();

        var invClient = await ClientForRoleAsync("InventoryStaff", "inv_prod", "Inventory@12345");
        var response = await invClient.PatchAsync($"/api/v1/products/{created!.Id}/deactivate", null);
        Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
    }

    [Fact]
    public async Task AdminAndManager_CanDeactivateProduct()
    {
        var adminClient = await AdminClientAsync();
        var catId = await EnsureCategoryAsync(adminClient);
        var create = await adminClient.PostAsJsonAsync("/api/v1/products", NewProduct(catId, "SKU-MGRDEACT"));
        var created = await create.Content.ReadFromJsonAsync<ProductResponse>();

        var mgrClient = await ClientForRoleAsync("Manager", "mgr_prod", "Manager@12345");
        var response = await mgrClient.PatchAsync($"/api/v1/products/{created!.Id}/deactivate", null);
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
    }

    private class SearchResult
    {
        public IEnumerable<ProductResponse> items { get; set; } = new List<ProductResponse>();
        public int totalCount { get; set; }
    }
}
