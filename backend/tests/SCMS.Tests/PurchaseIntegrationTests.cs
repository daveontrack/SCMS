using System.Net;
using System.Net.Http.Json;
using SCMS.Api.DTOs;
using SCMS.Api.Models;
using Xunit;

namespace SCMS.Tests;

public class PurchaseIntegrationTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;

    public PurchaseIntegrationTests(TestWebApplicationFactory factory)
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

    private async Task<Guid> EnsureCategoryAsync(HttpClient client, string name)
    {
        var cats = await client.GetFromJsonAsync<IEnumerable<CategoryResponse>>("/api/v1/categories?includeInactive=true");
        var existing = cats!.FirstOrDefault(c => c.Name == name);
        if (existing is not null) return existing.Id;
        var response = await client.PostAsJsonAsync("/api/v1/categories", new CreateCategoryRequest { Name = name });
        var created = await response.Content.ReadFromJsonAsync<CategoryResponse>();
        return created!.Id;
    }

    private async Task<(Guid SupplierId, Guid ProductId)> SetupAsync(HttpClient client, string tag)
    {
        var supResp = await client.PostAsJsonAsync("/api/v1/suppliers", new CreateSupplierRequest { Name = "P5TestSupp " + tag });
        var sup = await supResp.Content.ReadFromJsonAsync<SupplierResponse>();
        var catId = await EnsureCategoryAsync(client, "P5TestCat " + tag);
        var prodResp = await client.PostAsJsonAsync("/api/v1/products", new CreateProductRequest
        {
            Sku = "P5T-" + tag,
            Name = "P5TestProd " + tag,
            CategoryId = catId,
            Unit = "pcs",
            CostPrice = 10m,
            SellingPrice = 15m
        });
        var prod = await prodResp.Content.ReadFromJsonAsync<ProductResponse>();
        return (sup!.Id, prod!.Id);
    }

    [Fact]
    public async Task CreatePurchase_InitialStatusDraft()
    {
        var client = await AdminClientAsync();
        var (supId, prodId) = await SetupAsync(client, "DRAFT1");

        var response = await client.PostAsJsonAsync("/api/v1/purchases", new CreatePurchaseOrderRequest
        {
            SupplierId = supId,
            Items = new List<CreatePurchaseOrderItemRequest>
            {
                new() { ProductId = prodId, Quantity = 5m, UnitCost = 12m }
            }
        });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var po = await response.Content.ReadFromJsonAsync<PurchaseOrderResponse>();
        Assert.Equal(PurchaseStatus.Draft, po!.Status);
        Assert.Equal(60m, po.TotalAmount);
    }

    [Fact]
    public async Task PartialAndCompleteReceive_UpdatesStockAndStatus()
    {
        var client = await AdminClientAsync();
        var (supId, prodId) = await SetupAsync(client, "RECV1");

        var create = await client.PostAsJsonAsync("/api/v1/purchases", new CreatePurchaseOrderRequest
        {
            SupplierId = supId,
            Items = new List<CreatePurchaseOrderItemRequest>
            {
                new() { ProductId = prodId, Quantity = 10m, UnitCost = 12m }
            }
        });
        var po = await create.Content.ReadFromJsonAsync<PurchaseOrderResponse>();

        var orderResp = await client.PostAsync($"/api/v1/purchases/{po!.Id}/order", null);
        Assert.Equal(HttpStatusCode.OK, orderResp.StatusCode);

        var r1 = await client.PostAsJsonAsync($"/api/v1/purchases/{po.Id}/receive", new ReceivePurchaseRequest
        {
            Items = new List<ReceivePurchaseItemRequest>
            {
                new() { ProductId = prodId, Quantity = 4m }
            }
        });
        Assert.Equal(HttpStatusCode.OK, r1.StatusCode);
        var po1 = await r1.Content.ReadFromJsonAsync<PurchaseOrderResponse>();
        Assert.Equal(PurchaseStatus.PartiallyReceived, po1!.Status);

        var stock1 = await client.GetFromJsonAsync<StockResponse>($"/api/v1/inventory/stock/{prodId}");
        Assert.Equal(4m, stock1!.CurrentStock);

        var r2 = await client.PostAsJsonAsync($"/api/v1/purchases/{po.Id}/receive", new ReceivePurchaseRequest
        {
            Items = new List<ReceivePurchaseItemRequest>
            {
                new() { ProductId = prodId, Quantity = 6m }
            }
        });
        Assert.Equal(HttpStatusCode.OK, r2.StatusCode);
        var po2 = await r2.Content.ReadFromJsonAsync<PurchaseOrderResponse>();
        Assert.Equal(PurchaseStatus.Received, po2!.Status);

        var stock2 = await client.GetFromJsonAsync<StockResponse>($"/api/v1/inventory/stock/{prodId}");
        Assert.Equal(10m, stock2!.CurrentStock);
    }

    [Fact]
    public async Task OverReceive_ReturnsConflict()
    {
        var client = await AdminClientAsync();
        var (supId, prodId) = await SetupAsync(client, "OVER1");

        var create = await client.PostAsJsonAsync("/api/v1/purchases", new CreatePurchaseOrderRequest
        {
            SupplierId = supId,
            Items = new List<CreatePurchaseOrderItemRequest>
            {
                new() { ProductId = prodId, Quantity = 5m, UnitCost = 12m }
            }
        });
        var po = await create.Content.ReadFromJsonAsync<PurchaseOrderResponse>();
        await client.PostAsync($"/api/v1/purchases/{po!.Id}/order", null);

        var r = await client.PostAsJsonAsync($"/api/v1/purchases/{po.Id}/receive", new ReceivePurchaseRequest
        {
            Items = new List<ReceivePurchaseItemRequest>
            {
                new() { ProductId = prodId, Quantity = 10m }
            }
        });
        Assert.Equal(HttpStatusCode.Conflict, r.StatusCode);
    }

    [Fact]
    public async Task DuplicateReceiveAfterComplete_ReturnsConflict()
    {
        var client = await AdminClientAsync();
        var (supId, prodId) = await SetupAsync(client, "DUP1");

        var create = await client.PostAsJsonAsync("/api/v1/purchases", new CreatePurchaseOrderRequest
        {
            SupplierId = supId,
            Items = new List<CreatePurchaseOrderItemRequest>
            {
                new() { ProductId = prodId, Quantity = 3m, UnitCost = 12m }
            }
        });
        var po = await create.Content.ReadFromJsonAsync<PurchaseOrderResponse>();
        await client.PostAsync($"/api/v1/purchases/{po!.Id}/order", null);
        await client.PostAsJsonAsync($"/api/v1/purchases/{po.Id}/receive", new ReceivePurchaseRequest
        {
            Items = new List<ReceivePurchaseItemRequest> { new() { ProductId = prodId, Quantity = 3m } }
        });

        var r = await client.PostAsJsonAsync($"/api/v1/purchases/{po.Id}/receive", new ReceivePurchaseRequest
        {
            Items = new List<ReceivePurchaseItemRequest> { new() { ProductId = prodId, Quantity = 1m } }
        });
        Assert.Equal(HttpStatusCode.Conflict, r.StatusCode);
    }

    [Fact]
    public async Task InvalidSupplier_ReturnsNotFound()
    {
        var client = await AdminClientAsync();
        var catId = await EnsureCategoryAsync(client, "P5TestCat INV");
        var prodResp = await client.PostAsJsonAsync("/api/v1/products", new CreateProductRequest
        {
            Sku = "P5T-INV",
            Name = "P5TestProd INV",
            CategoryId = catId,
            Unit = "pcs",
            CostPrice = 10m,
            SellingPrice = 15m
        });
        var prod = await prodResp.Content.ReadFromJsonAsync<ProductResponse>();

        var response = await client.PostAsJsonAsync("/api/v1/purchases", new CreatePurchaseOrderRequest
        {
            SupplierId = Guid.NewGuid(),
            Items = new List<CreatePurchaseOrderItemRequest>
            {
                new() { ProductId = prod!.Id, Quantity = 1m, UnitCost = 1m }
            }
        });
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}