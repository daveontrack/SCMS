using System.Linq;
using System.Net;
using System.Net.Http.Json;
using SCMS.Api.DTOs;
using SCMS.Api.Models;
using Xunit;

namespace SCMS.Tests;

public class InventoryIntegrationTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;

    public InventoryIntegrationTests(TestWebApplicationFactory factory)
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

    private async Task<Guid> EnsureCategoryAsync(HttpClient client, string name = "InvTestCategory")
    {
        var cats = await client.GetFromJsonAsync<IEnumerable<CategoryResponse>>("/api/v1/categories?includeInactive=true");
        var existing = cats!.FirstOrDefault(c => c.Name == name);
        if (existing is not null) return existing.Id;

        var response = await client.PostAsJsonAsync("/api/v1/categories", new CreateCategoryRequest { Name = name });
        var created = await response.Content.ReadFromJsonAsync<CategoryResponse>();
        return created!.Id;
    }

    private async Task<Guid> CreateProductAsync(HttpClient client, Guid categoryId, string sku)
    {
        var response = await client.PostAsJsonAsync("/api/v1/products", new CreateProductRequest
        {
            Sku = sku,
            Name = "InvProd " + sku,
            CategoryId = categoryId,
            Unit = "pcs",
            CostPrice = 10m,
            SellingPrice = 15m
        });
        var created = await response.Content.ReadFromJsonAsync<ProductResponse>();
        return created!.Id;
    }

    private async Task RecordMovementAsync(HttpClient client, Guid productId, StockMovementType type, decimal qty, string? reason = null)
    {
        await client.PostAsJsonAsync("/api/v1/inventory/adjustments", new CreateStockMovementRequest
        {
            ProductId = productId,
            MovementType = type,
            Quantity = qty,
            Reason = reason ?? "test"
        });
    }

    [Fact]
    public async Task OpeningStock_SetsBalance()
    {
        var client = await AdminClientAsync();
        var catId = await EnsureCategoryAsync(client);
        var prodId = await CreateProductAsync(client, catId, "OS-1");

        var response = await client.PostAsJsonAsync("/api/v1/inventory/adjustments", new CreateStockMovementRequest
        {
            ProductId = prodId,
            MovementType = StockMovementType.OpeningStock,
            Quantity = 10m,
            Reason = "initial"
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var stock = await client.GetFromJsonAsync<StockResponse>($"/api/v1/inventory/stock/{prodId}");
        Assert.Equal(10m, stock!.CurrentStock);
    }

    [Fact]
    public async Task StockIncrease_UpdatesBalance()
    {
        var client = await AdminClientAsync();
        var catId = await EnsureCategoryAsync(client);
        var prodId = await CreateProductAsync(client, catId, "INC-1");

        await RecordMovementAsync(client, prodId, StockMovementType.OpeningStock, 5m);
        var response = await client.PostAsJsonAsync("/api/v1/inventory/adjustments", new CreateStockMovementRequest
        {
            ProductId = prodId,
            MovementType = StockMovementType.StockIncrease,
            Quantity = 3m,
            Reason = "restock"
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var stock = await client.GetFromJsonAsync<StockResponse>($"/api/v1/inventory/stock/{prodId}");
        Assert.Equal(8m, stock!.CurrentStock);
    }

    [Fact]
    public async Task StockDecrease_UpdatesBalance()
    {
        var client = await AdminClientAsync();
        var catId = await EnsureCategoryAsync(client);
        var prodId = await CreateProductAsync(client, catId, "DEC-1");

        await RecordMovementAsync(client, prodId, StockMovementType.OpeningStock, 5m);
        var response = await client.PostAsJsonAsync("/api/v1/inventory/adjustments", new CreateStockMovementRequest
        {
            ProductId = prodId,
            MovementType = StockMovementType.StockDecrease,
            Quantity = 2m,
            Reason = "usage"
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var stock = await client.GetFromJsonAsync<StockResponse>($"/api/v1/inventory/stock/{prodId}");
        Assert.Equal(3m, stock!.CurrentStock);
    }

    [Fact]
    public async Task InsufficientStock_ReturnsConflict()
    {
        var client = await AdminClientAsync();
        var catId = await EnsureCategoryAsync(client);
        var prodId = await CreateProductAsync(client, catId, "INSUF-1");

        await RecordMovementAsync(client, prodId, StockMovementType.OpeningStock, 2m);
        var response = await client.PostAsJsonAsync("/api/v1/inventory/adjustments", new CreateStockMovementRequest
        {
            ProductId = prodId,
            MovementType = StockMovementType.StockDecrease,
            Quantity = 5m,
            Reason = "too much"
        });
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);

        var stock = await client.GetFromJsonAsync<StockResponse>($"/api/v1/inventory/stock/{prodId}");
        Assert.Equal(2m, stock!.CurrentStock);
    }

    [Fact]
    public async Task ZeroQuantity_ReturnsBadRequest()
    {
        var client = await AdminClientAsync();
        var catId = await EnsureCategoryAsync(client);
        var prodId = await CreateProductAsync(client, catId, "ZERO-1");

        var response = await client.PostAsJsonAsync("/api/v1/inventory/adjustments", new CreateStockMovementRequest
        {
            ProductId = prodId,
            MovementType = StockMovementType.StockIncrease,
            Quantity = 0m,
            Reason = "zero"
        });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task NegativeQuantity_ReturnsBadRequest()
    {
        var client = await AdminClientAsync();
        var catId = await EnsureCategoryAsync(client);
        var prodId = await CreateProductAsync(client, catId, "NEG-1");

        var response = await client.PostAsJsonAsync("/api/v1/inventory/adjustments", new CreateStockMovementRequest
        {
            ProductId = prodId,
            MovementType = StockMovementType.StockIncrease,
            Quantity = -3m,
            Reason = "neg"
        });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task InvalidProduct_ReturnsNotFound()
    {
        var client = await AdminClientAsync();
        var response = await client.PostAsJsonAsync("/api/v1/inventory/adjustments", new CreateStockMovementRequest
        {
            ProductId = Guid.NewGuid(),
            MovementType = StockMovementType.StockIncrease,
            Quantity = 1m,
            Reason = "x"
        });
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task InactiveProduct_Rejected()
    {
        var client = await AdminClientAsync();
        var catId = await EnsureCategoryAsync(client);
        var prodId = await CreateProductAsync(client, catId, "INACT-1");
        await client.PatchAsync($"/api/v1/products/{prodId}/deactivate", null);

        var response = await client.PostAsJsonAsync("/api/v1/inventory/adjustments", new CreateStockMovementRequest
        {
            ProductId = prodId,
            MovementType = StockMovementType.StockIncrease,
            Quantity = 1m,
            Reason = "x"
        });
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Unauthorized_NoToken_Returns401()
    {
        var client = _factory.CreateClient();
        var response = await client.GetAsync("/api/v1/inventory/stock");
        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task MovementHistory_ReturnsMovements()
    {
        var client = await AdminClientAsync();
        var catId = await EnsureCategoryAsync(client);
        var prodId = await CreateProductAsync(client, catId, "HIST-1");

        await RecordMovementAsync(client, prodId, StockMovementType.OpeningStock, 5m);
        var response = await client.GetAsync($"/api/v1/inventory/movements?productId={prodId}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<MovementPage>();
        Assert.True(body!.items.Count() >= 1);
    }

    [Fact]
    public async Task Reversal_CreatesCompensatingMovement()
    {
        var client = await AdminClientAsync();
        var catId = await EnsureCategoryAsync(client);
        var prodId = await CreateProductAsync(client, catId, "REV-1");

        await RecordMovementAsync(client, prodId, StockMovementType.OpeningStock, 5m);
        var moves = await client.GetFromJsonAsync<MovementPage>($"/api/v1/inventory/movements?productId={prodId}");
        var original = moves!.items.First();

        var response = await client.PostAsJsonAsync($"/api/v1/inventory/movements/{original.Id}/reverse", new ReverseStockMovementRequest
        {
            Reason = "mistake"
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var stock = await client.GetFromJsonAsync<StockResponse>($"/api/v1/inventory/stock/{prodId}");
        Assert.Equal(0m, stock!.CurrentStock);
    }

    [Fact]
    public async Task DuplicateReversal_ReturnsConflict()
    {
        var client = await AdminClientAsync();
        var catId = await EnsureCategoryAsync(client);
        var prodId = await CreateProductAsync(client, catId, "DUPREV-1");

        await RecordMovementAsync(client, prodId, StockMovementType.OpeningStock, 5m);
        var moves = await client.GetFromJsonAsync<MovementPage>($"/api/v1/inventory/movements?productId={prodId}");
        var original = moves!.items.First();

        await client.PostAsJsonAsync($"/api/v1/inventory/movements/{original.Id}/reverse", new ReverseStockMovementRequest { Reason = "first" });
        var response = await client.PostAsJsonAsync($"/api/v1/inventory/movements/{original.Id}/reverse", new ReverseStockMovementRequest { Reason = "second" });
        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task ReversalOfReversal_Rejected()
    {
        var client = await AdminClientAsync();
        var catId = await EnsureCategoryAsync(client);
        var prodId = await CreateProductAsync(client, catId, "REVREV-1");

        await RecordMovementAsync(client, prodId, StockMovementType.OpeningStock, 5m);
        var moves = await client.GetFromJsonAsync<MovementPage>($"/api/v1/inventory/movements?productId={prodId}");
        var original = moves!.items.First();
        var revResp = await client.PostAsJsonAsync($"/api/v1/inventory/movements/{original.Id}/reverse", new ReverseStockMovementRequest { Reason = "first" });
        var reversal = await revResp.Content.ReadFromJsonAsync<StockMovementResponse>();

        var response = await client.PostAsJsonAsync($"/api/v1/inventory/movements/{reversal!.Id}/reverse", new ReverseStockMovementRequest { Reason = "reverse reversal" });
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task LowStockThreshold_AndFiltering()
    {
        var client = await AdminClientAsync();
        var catId = await EnsureCategoryAsync(client);
        var prodId = await CreateProductAsync(client, catId, "LOW-1");

        await RecordMovementAsync(client, prodId, StockMovementType.OpeningStock, 3m);
        await client.PutAsJsonAsync($"/api/v1/inventory/thresholds/{prodId}", new SetLowStockThresholdRequest { LowStockThreshold = 5m });

        var stock = await client.GetFromJsonAsync<StockResponse>($"/api/v1/inventory/stock/{prodId}");
        Assert.True(stock!.IsLowStock);

        var lowList = await client.GetFromJsonAsync<List<StockResponse>>("/api/v1/inventory/low-stock");
        Assert.Contains(lowList!, s => s.ProductId == prodId);
    }

    [Fact]
    public async Task Reconciliation_ReturnsOkStatus()
    {
        var client = await AdminClientAsync();
        var catId = await EnsureCategoryAsync(client);
        var prodId = await CreateProductAsync(client, catId, "RECON-1");

        await RecordMovementAsync(client, prodId, StockMovementType.OpeningStock, 7m);

        var result = await client.GetFromJsonAsync<List<ReconciliationResponse>>("/api/v1/inventory/reconcile");
        var entry = result!.First(r => r.ProductId == prodId);
        Assert.Equal("OK", entry.Status);
        Assert.Equal(0m, entry.Difference);
    }

    [Fact]
    public async Task InventoryStaff_CanAdjust_ButNotReverseOrThreshold()
    {
        var adminClient = await AdminClientAsync();
        var catId = await EnsureCategoryAsync(adminClient);
        var prodId = await CreateProductAsync(adminClient, catId, "PERM-1");
        await RecordMovementAsync(adminClient, prodId, StockMovementType.OpeningStock, 5m);
        var moves = await adminClient.GetFromJsonAsync<MovementPage>($"/api/v1/inventory/movements?productId={prodId}");
        var original = moves!.items.First();

        var invClient = await ClientForRoleAsync("InventoryStaff", "inv_inv", "Inventory@12345");

        var adjust = await invClient.PostAsJsonAsync("/api/v1/inventory/adjustments", new CreateStockMovementRequest
        {
            ProductId = prodId,
            MovementType = StockMovementType.StockIncrease,
            Quantity = 1m,
            Reason = "x"
        });
        Assert.Equal(HttpStatusCode.Created, adjust.StatusCode);

        var reverse = await invClient.PostAsJsonAsync($"/api/v1/inventory/movements/{original.Id}/reverse", new ReverseStockMovementRequest { Reason = "x" });
        Assert.Equal(HttpStatusCode.Forbidden, reverse.StatusCode);

        var thresh = await invClient.PutAsJsonAsync($"/api/v1/inventory/thresholds/{prodId}", new SetLowStockThresholdRequest { LowStockThreshold = 2m });
        Assert.Equal(HttpStatusCode.Forbidden, thresh.StatusCode);
    }

    [Fact]
    public async Task Cashier_CanViewStock_ButNotAdjust()
    {
        var adminClient = await AdminClientAsync();
        var catId = await EnsureCategoryAsync(adminClient);
        var prodId = await CreateProductAsync(adminClient, catId, "CASH-1");

        var cashierClient = await ClientForRoleAsync("Cashier", "cash_inv", "Cashier@12345");

        var view = await cashierClient.GetAsync($"/api/v1/inventory/stock/{prodId}");
        Assert.Equal(HttpStatusCode.OK, view.StatusCode);

        var adjust = await cashierClient.PostAsJsonAsync("/api/v1/inventory/adjustments", new CreateStockMovementRequest
        {
            ProductId = prodId,
            MovementType = StockMovementType.StockIncrease,
            Quantity = 1m,
            Reason = "x"
        });
        Assert.Equal(HttpStatusCode.Forbidden, adjust.StatusCode);
    }

    [Fact]
    public async Task TransactionRollback_OnFailure()
    {
        // Invalid product id causes failure; ensure no partial state. Hard to assert directly;
        // verify that a valid movement still works after a failed one.
        var client = await AdminClientAsync();
        var catId = await EnsureCategoryAsync(client);
        var prodId = await CreateProductAsync(client, catId, "TX-1");

        await RecordMovementAsync(client, prodId, StockMovementType.OpeningStock, 4m);

        // Attempt insufficient decrease (should fail, no change).
        var fail = await client.PostAsJsonAsync("/api/v1/inventory/adjustments", new CreateStockMovementRequest
        {
            ProductId = prodId,
            MovementType = StockMovementType.StockDecrease,
            Quantity = 10m,
            Reason = "too much"
        });
        Assert.Equal(HttpStatusCode.Conflict, fail.StatusCode);

        var stock = await client.GetFromJsonAsync<StockResponse>($"/api/v1/inventory/stock/{prodId}");
        Assert.Equal(4m, stock!.CurrentStock);
    }

    private class MovementPage
    {
        public IEnumerable<StockMovementResponse> items { get; set; } = new List<StockMovementResponse>();
        public int totalCount { get; set; }
    }
}
