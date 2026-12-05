using System.Net;
using System.Net.Http.Json;
using SCMS.Api.DTOs;
using SCMS.Api.Models;
using Xunit;

namespace SCMS.Tests;

public class SaleIntegrationTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;

    public SaleIntegrationTests(TestWebApplicationFactory factory)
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

    private async Task<Guid> CreateProductAsync(HttpClient client, Guid catId, string sku, decimal sell = 15m, decimal cost = 10m)
    {
        var response = await client.PostAsJsonAsync("/api/v1/products", new CreateProductRequest
        {
            Sku = sku,
            Name = "SaleProd " + sku,
            CategoryId = catId,
            Unit = "pcs",
            CostPrice = cost,
            SellingPrice = sell
        });
        var created = await response.Content.ReadFromJsonAsync<ProductResponse>();
        return created!.Id;
    }

    private async Task SetStockAsync(HttpClient client, Guid prodId, decimal qty)
    {
        await client.PostAsJsonAsync("/api/v1/inventory/adjustments", new CreateStockMovementRequest
        {
            ProductId = prodId,
            MovementType = StockMovementType.OpeningStock,
            Quantity = qty,
            Reason = "initial"
        });
    }

    [Fact]
    public async Task CreateSale_DraftWithWalkIn()
    {
        var client = await AdminClientAsync();
        var response = await client.PostAsJsonAsync("/api/v1/sales", new CreateSaleRequest { Notes = "walk-in" });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var sale = await response.Content.ReadFromJsonAsync<SaleResponse>();
        Assert.Equal(SaleStatus.Draft, sale!.Status);
        Assert.Null(sale.CustomerId);
    }

    [Fact]
    public async Task AddItem_UsesServerPrice()
    {
        var client = await AdminClientAsync();
        var catId = await EnsureCategoryAsync(client, "SaleCat PRICE");
        var prodId = await CreateProductAsync(client, catId, "SP-PRICE", 15m, 10m);
        await SetStockAsync(client, prodId, 10m);

        var create = await client.PostAsJsonAsync("/api/v1/sales", new CreateSaleRequest());
        var sale = await create.Content.ReadFromJsonAsync<SaleResponse>();

        var add = await client.PostAsJsonAsync($"/api/v1/sales/{sale!.Id}/items", new AddSaleItemRequest { ProductId = prodId, Quantity = 2m });
        Assert.Equal(HttpStatusCode.OK, add.StatusCode);
        var item = await add.Content.ReadFromJsonAsync<SaleItemResponse>();
        Assert.Equal(15m, item!.UnitPrice);
        Assert.Equal(30m, item.LineTotal);

        var reloaded = await client.GetFromJsonAsync<SaleResponse>($"/api/v1/sales/{sale.Id}");
        Assert.Equal(30m, reloaded!.Subtotal);
        Assert.Equal(30m, reloaded.TotalAmount);
    }

    [Fact]
    public async Task Payment_CashAndChange()
    {
        var client = await AdminClientAsync();
        var catId = await EnsureCategoryAsync(client, "SaleCat PAY");
        var prodId = await CreateProductAsync(client, catId, "SP-PAY", 10m, 5m);
        await SetStockAsync(client, prodId, 5m);

        var create = await client.PostAsJsonAsync("/api/v1/sales", new CreateSaleRequest());
        var sale = await create.Content.ReadFromJsonAsync<SaleResponse>();
        await client.PostAsJsonAsync($"/api/v1/sales/{sale!.Id}/items", new AddSaleItemRequest { ProductId = prodId, Quantity = 2m });

        var pay = await client.PostAsJsonAsync($"/api/v1/sales/{sale.Id}/payments", new CreatePaymentRequest { PaymentMethod = PaymentMethod.Cash, Amount = 25m });
        Assert.Equal(HttpStatusCode.OK, pay.StatusCode);

        var complete = await client.PostAsync($"/api/v1/sales/{sale.Id}/complete", null);
        Assert.Equal(HttpStatusCode.OK, complete.StatusCode);
        var done = await complete.Content.ReadFromJsonAsync<SaleResponse>();
        Assert.Equal(SaleStatus.Completed, done!.Status);
        Assert.Equal(20m, done.TotalAmount);
        Assert.Equal(25m, done.PaidAmount);
        Assert.Equal(5m, done.ChangeAmount);

        var stock = await client.GetFromJsonAsync<StockResponse>($"/api/v1/inventory/stock/{prodId}");
        Assert.Equal(3m, stock!.CurrentStock);
    }

    [Fact]
    public async Task SplitPayments_UnderpaymentRejected()
    {
        var client = await AdminClientAsync();
        var catId = await EnsureCategoryAsync(client, "SaleCat SPLIT");
        var prodId = await CreateProductAsync(client, catId, "SP-SPLIT", 10m, 5m);
        await SetStockAsync(client, prodId, 5m);

        var create = await client.PostAsJsonAsync("/api/v1/sales", new CreateSaleRequest());
        var sale = await create.Content.ReadFromJsonAsync<SaleResponse>();
        await client.PostAsJsonAsync($"/api/v1/sales/{sale!.Id}/items", new AddSaleItemRequest { ProductId = prodId, Quantity = 2m });

        await client.PostAsJsonAsync($"/api/v1/sales/{sale.Id}/payments", new CreatePaymentRequest { PaymentMethod = PaymentMethod.Cash, Amount = 10m });
        await client.PostAsJsonAsync($"/api/v1/sales/{sale.Id}/payments", new CreatePaymentRequest { PaymentMethod = PaymentMethod.Telebirr, Amount = 5m, ReferenceNumber = "T123" });

        var complete = await client.PostAsync($"/api/v1/sales/{sale.Id}/complete", null);
        Assert.Equal(HttpStatusCode.Conflict, complete.StatusCode);
    }

    [Fact]
    public async Task Complete_InsufficientStock_Conflict()
    {
        var client = await AdminClientAsync();
        var catId = await EnsureCategoryAsync(client, "SaleCat INSUF");
        var prodId = await CreateProductAsync(client, catId, "SP-INSUF", 10m, 5m);
        await SetStockAsync(client, prodId, 1m);

        var create = await client.PostAsJsonAsync("/api/v1/sales", new CreateSaleRequest());
        var sale = await create.Content.ReadFromJsonAsync<SaleResponse>();
        await client.PostAsJsonAsync($"/api/v1/sales/{sale!.Id}/items", new AddSaleItemRequest { ProductId = prodId, Quantity = 5m });
        await client.PostAsJsonAsync($"/api/v1/sales/{sale.Id}/payments", new CreatePaymentRequest { PaymentMethod = PaymentMethod.Cash, Amount = 50m });

        var complete = await client.PostAsync($"/api/v1/sales/{sale.Id}/complete", null);
        Assert.Equal(HttpStatusCode.Conflict, complete.StatusCode);

        var stock = await client.GetFromJsonAsync<StockResponse>($"/api/v1/inventory/stock/{prodId}");
        Assert.Equal(1m, stock!.CurrentStock);
    }

    [Fact]
    public async Task DuplicateComplete_NoDoubleDeduction()
    {
        var client = await AdminClientAsync();
        var catId = await EnsureCategoryAsync(client, "SaleCat DUP");
        var prodId = await CreateProductAsync(client, catId, "SP-DUP", 10m, 5m);
        await SetStockAsync(client, prodId, 5m);

        var create = await client.PostAsJsonAsync("/api/v1/sales", new CreateSaleRequest());
        var sale = await create.Content.ReadFromJsonAsync<SaleResponse>();
        await client.PostAsJsonAsync($"/api/v1/sales/{sale!.Id}/items", new AddSaleItemRequest { ProductId = prodId, Quantity = 2m });
        await client.PostAsJsonAsync($"/api/v1/sales/{sale.Id}/payments", new CreatePaymentRequest { PaymentMethod = PaymentMethod.Cash, Amount = 20m });

        var c1 = await client.PostAsync($"/api/v1/sales/{sale.Id}/complete", null);
        Assert.Equal(HttpStatusCode.OK, c1.StatusCode);
        var c2 = await client.PostAsync($"/api/v1/sales/{sale.Id}/complete", null);
        Assert.Equal(HttpStatusCode.OK, c2.StatusCode);

        var stock = await client.GetFromJsonAsync<StockResponse>($"/api/v1/inventory/stock/{prodId}");
        Assert.Equal(3m, stock!.CurrentStock);
    }

    [Fact]
    public async Task CancelCompleted_RestoresStock()
    {
        var client = await AdminClientAsync();
        var catId = await EnsureCategoryAsync(client, "SaleCat CANCEL");
        var prodId = await CreateProductAsync(client, catId, "SP-CANCEL", 10m, 5m);
        await SetStockAsync(client, prodId, 5m);

        var create = await client.PostAsJsonAsync("/api/v1/sales", new CreateSaleRequest());
        var sale = await create.Content.ReadFromJsonAsync<SaleResponse>();
        await client.PostAsJsonAsync($"/api/v1/sales/{sale!.Id}/items", new AddSaleItemRequest { ProductId = prodId, Quantity = 2m });
        await client.PostAsJsonAsync($"/api/v1/sales/{sale.Id}/payments", new CreatePaymentRequest { PaymentMethod = PaymentMethod.Cash, Amount = 20m });
        await client.PostAsync($"/api/v1/sales/{sale.Id}/complete", null);

        var cancel = await client.PostAsJsonAsync($"/api/v1/sales/{sale.Id}/cancel", new CancelSaleRequest { Reason = "customer changed mind" });
        Assert.Equal(HttpStatusCode.OK, cancel.StatusCode);
        var cancelled = await cancel.Content.ReadFromJsonAsync<SaleResponse>();
        Assert.Equal(SaleStatus.Cancelled, cancelled!.Status);

        var stock = await client.GetFromJsonAsync<StockResponse>($"/api/v1/inventory/stock/{prodId}");
        Assert.Equal(5m, stock!.CurrentStock);

        // duplicate cancel
        var cancel2 = await client.PostAsJsonAsync($"/api/v1/sales/{sale.Id}/cancel", new CancelSaleRequest { Reason = "again" });
        Assert.Equal(HttpStatusCode.OK, cancel2.StatusCode);
    }

    [Fact]
    public async Task InvalidPaymentAmount_BadRequest()
    {
        var client = await AdminClientAsync();
        var create = await client.PostAsJsonAsync("/api/v1/sales", new CreateSaleRequest());
        var sale = await create.Content.ReadFromJsonAsync<SaleResponse>();
        var pay = await client.PostAsJsonAsync($"/api/v1/sales/{sale!.Id}/payments", new CreatePaymentRequest { PaymentMethod = PaymentMethod.Cash, Amount = 0m });
        Assert.Equal(HttpStatusCode.BadRequest, pay.StatusCode);
    }

    [Fact]
    public async Task NonCashOverpayment_Rejected()
    {
        var client = await AdminClientAsync();
        var catId = await EnsureCategoryAsync(client, "SaleCat NCO");
        var prodId = await CreateProductAsync(client, catId, "SP-NCO", 10m, 5m);
        await SetStockAsync(client, prodId, 5m);

        var create = await client.PostAsJsonAsync("/api/v1/sales", new CreateSaleRequest());
        var sale = await create.Content.ReadFromJsonAsync<SaleResponse>();
        await client.PostAsJsonAsync($"/api/v1/sales/{sale!.Id}/items", new AddSaleItemRequest { ProductId = prodId, Quantity = 1m });

        var pay = await client.PostAsJsonAsync($"/api/v1/sales/{sale.Id}/payments", new CreatePaymentRequest { PaymentMethod = PaymentMethod.Telebirr, Amount = 20m, ReferenceNumber = "REF" });
        Assert.Equal(HttpStatusCode.Conflict, pay.StatusCode);
    }

    [Fact]
    public async Task Receipt_ReturnsSale()
    {
        var client = await AdminClientAsync();
        var create = await client.PostAsJsonAsync("/api/v1/sales", new CreateSaleRequest());
        var sale = await create.Content.ReadFromJsonAsync<SaleResponse>();
        var receipt = await client.GetAsync($"/api/v1/sales/{sale!.Id}/receipt");
        Assert.Equal(HttpStatusCode.OK, receipt.StatusCode);
    }
}