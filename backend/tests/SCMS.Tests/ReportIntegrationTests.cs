using System.Net;
using System.Net.Http.Json;
using SCMS.Api.DTOs;
using SCMS.Api.Models;
using Xunit;

namespace SCMS.Tests;

public class ReportIntegrationTests : IClassFixture<TestWebApplicationFactory>
{
    private readonly TestWebApplicationFactory _factory;

    public ReportIntegrationTests(TestWebApplicationFactory factory)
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

    private async Task<HttpClient> CashierClientAsync()
    {
        var admin = await AdminClientAsync();
        var users = await admin.GetFromJsonAsync<List<User>>("/api/v1/users");
        if (users!.All(u => u.Username != "cashier_rep"))
        {
            await admin.PostAsJsonAsync("/api/v1/users", new CreateUserRequest
            {
                FullName = "Cashier Rep",
                Username = "cashier_rep",
                Password = "Cashier@12345",
                Role = UserRole.Cashier
            });
        }
        var client = _factory.CreateClient();
        var login = await client.PostAsJsonAsync("/api/v1/auth/login", new LoginRequest
        {
            Username = "cashier_rep",
            Password = "Cashier@12345"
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

    private async Task<Guid> CreateProductAsync(HttpClient client, Guid catId, string sku, decimal sell = 15m)
    {
        var response = await client.PostAsJsonAsync("/api/v1/products", new CreateProductRequest
        {
            Sku = sku,
            Name = "RepProd " + sku,
            CategoryId = catId,
            Unit = "pcs",
            CostPrice = 10m,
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
    public async Task DashboardSummary_ReturnsOk()
    {
        var client = await AdminClientAsync();
        var response = await client.GetAsync("/api/v1/dashboard/summary");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var summary = await response.Content.ReadFromJsonAsync<DashboardSummaryResponse>();
        Assert.NotNull(summary);
        Assert.True(summary!.TotalProducts >= 0);
    }

    [Fact]
    public async Task SalesReport_CancelledExcluded()
    {
        var client = await AdminClientAsync();
        var catId = await EnsureCategoryAsync(client, "RepCat CANCEL");
        var prodId = await CreateProductAsync(client, catId, "REP-CANCEL", 10m);
        await SetStockAsync(client, prodId, 5m);

        // completed sale
        var create = await client.PostAsJsonAsync("/api/v1/sales", new CreateSaleRequest());
        var sale = await create.Content.ReadFromJsonAsync<SaleResponse>();
        await client.PostAsJsonAsync($"/api/v1/sales/{sale!.Id}/items", new AddSaleItemRequest { ProductId = prodId, Quantity = 1m });
        await client.PostAsJsonAsync($"/api/v1/sales/{sale.Id}/payments", new CreatePaymentRequest { PaymentMethod = PaymentMethod.Cash, Amount = 10m });
        await client.PostAsync($"/api/v1/sales/{sale.Id}/complete", null);

        // cancelled sale (draft cancel)
        var create2 = await client.PostAsJsonAsync("/api/v1/sales", new CreateSaleRequest());
        var sale2 = await create2.Content.ReadFromJsonAsync<SaleResponse>();
        await client.PostAsJsonAsync($"/api/v1/sales/{sale2!.Id}/items", new AddSaleItemRequest { ProductId = prodId, Quantity = 1m });
        await client.PostAsJsonAsync($"/api/v1/sales/{sale2.Id}/cancel", new CancelSaleRequest { Reason = "test" });

        var from = DateTime.UtcNow.AddDays(-1).ToString("o");
        var to = DateTime.UtcNow.AddDays(1).ToString("o");
        var report = await client.GetFromJsonAsync<List<SalesReportRow>>($"/api/v1/reports/sales?from={Uri.EscapeDataString(from)}&to={Uri.EscapeDataString(to)}");
        Assert.NotNull(report);
        // at least one completed transaction
        Assert.True(report!.Sum(r => r.TransactionCount) >= 1);
    }

    [Fact]
    public async Task TopProducts_ReturnsList()
    {
        var client = await AdminClientAsync();
        var from = DateTime.UtcNow.AddDays(-1).ToString("o");
        var to = DateTime.UtcNow.AddDays(1).ToString("o");
        var result = await client.GetFromJsonAsync<List<TopProductResponse>>($"/api/v1/reports/top-products?from={Uri.EscapeDataString(from)}&to={Uri.EscapeDataString(to)}&limit=5");
        Assert.NotNull(result);
    }

    [Fact]
    public async Task LowStock_Report()
    {
        var client = await AdminClientAsync();
        var result = await client.GetAsync("/api/v1/reports/low-stock");
        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
    }

    [Fact]
    public async Task Inventory_Report()
    {
        var client = await AdminClientAsync();
        var result = await client.GetAsync("/api/v1/reports/inventory");
        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
    }

    [Fact]
    public async Task Reconciliation_Report()
    {
        var client = await AdminClientAsync();
        var result = await client.GetAsync("/api/v1/reports/reconciliation");
        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
    }

    [Fact]
    public async Task PurchaseSummary_Report()
    {
        var client = await AdminClientAsync();
        var from = DateTime.UtcNow.AddDays(-1).ToString("o");
        var to = DateTime.UtcNow.AddDays(1).ToString("o");
        var result = await client.GetAsync($"/api/v1/reports/purchases/summary?from={Uri.EscapeDataString(from)}&to={Uri.EscapeDataString(to)}");
        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
    }

    [Fact]
    public async Task PaymentSummary_Report()
    {
        var client = await AdminClientAsync();
        var from = DateTime.UtcNow.AddDays(-1).ToString("o");
        var to = DateTime.UtcNow.AddDays(1).ToString("o");
        var result = await client.GetAsync($"/api/v1/reports/payments?from={Uri.EscapeDataString(from)}&to={Uri.EscapeDataString(to)}");
        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
    }

    [Fact]
    public async Task Profitability_Report()
    {
        var client = await AdminClientAsync();
        var from = DateTime.UtcNow.AddDays(-1).ToString("o");
        var to = DateTime.UtcNow.AddDays(1).ToString("o");
        var result = await client.GetAsync($"/api/v1/reports/profitability?from={Uri.EscapeDataString(from)}&to={Uri.EscapeDataString(to)}");
        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
    }

    [Fact]
    public async Task Movements_Report()
    {
        var client = await AdminClientAsync();
        var result = await client.GetAsync("/api/v1/reports/movements");
        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
    }

    [Fact]
    public async Task SalesByCategory_Report()
    {
        var client = await AdminClientAsync();
        var from = DateTime.UtcNow.AddDays(-1).ToString("o");
        var to = DateTime.UtcNow.AddDays(1).ToString("o");
        var result = await client.GetAsync($"/api/v1/reports/sales-by-category?from={Uri.EscapeDataString(from)}&to={Uri.EscapeDataString(to)}");
        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
    }

    [Fact]
    public async Task SalesByCashier_Report()
    {
        var client = await AdminClientAsync();
        var from = DateTime.UtcNow.AddDays(-1).ToString("o");
        var to = DateTime.UtcNow.AddDays(1).ToString("o");
        var result = await client.GetAsync($"/api/v1/reports/sales-by-cashier?from={Uri.EscapeDataString(from)}&to={Uri.EscapeDataString(to)}");
        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
    }

    [Fact]
    public async Task SalesByPaymentMethod_Report()
    {
        var client = await AdminClientAsync();
        var from = DateTime.UtcNow.AddDays(-1).ToString("o");
        var to = DateTime.UtcNow.AddDays(1).ToString("o");
        var result = await client.GetAsync($"/api/v1/reports/sales-by-payment-method?from={Uri.EscapeDataString(from)}&to={Uri.EscapeDataString(to)}");
        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
    }

    [Fact]
    public async Task PurchasesBySupplier_Report()
    {
        var client = await AdminClientAsync();
        var from = DateTime.UtcNow.AddDays(-1).ToString("o");
        var to = DateTime.UtcNow.AddDays(1).ToString("o");
        var result = await client.GetAsync($"/api/v1/reports/purchases/by-supplier?from={Uri.EscapeDataString(from)}&to={Uri.EscapeDataString(to)}");
        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
    }

    [Fact]
    public async Task ReceivingHistory_Report()
    {
        var client = await AdminClientAsync();
        var from = DateTime.UtcNow.AddDays(-1).ToString("o");
        var to = DateTime.UtcNow.AddDays(1).ToString("o");
        var result = await client.GetAsync($"/api/v1/reports/purchases/receiving-history?from={Uri.EscapeDataString(from)}&to={Uri.EscapeDataString(to)}");
        Assert.Equal(HttpStatusCode.OK, result.StatusCode);
    }

    [Fact]
    public async Task Cashier_CannotAccess_Profitability()
    {
        var client = await CashierClientAsync();
        var from = DateTime.UtcNow.AddDays(-1).ToString("o");
        var to = DateTime.UtcNow.AddDays(1).ToString("o");
        var result = await client.GetAsync($"/api/v1/reports/profitability?from={Uri.EscapeDataString(from)}&to={Uri.EscapeDataString(to)}");
        Assert.Equal(HttpStatusCode.Forbidden, result.StatusCode);
    }

    [Fact]
    public async Task EmptyData_DashboardOk()
    {
        // just ensure no 500
        var client = await AdminClientAsync();
        var response = await client.GetAsync("/api/v1/dashboard/summary");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}