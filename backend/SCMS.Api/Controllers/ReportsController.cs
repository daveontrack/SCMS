using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SCMS.Api.DTOs;
using SCMS.Api.Models;
using SCMS.Api.Services;

namespace SCMS.Api.Controllers;

[ApiController]
[Route("api/reports")]
[Route("api/v1/reports")]
[Authorize]
public class ReportsController : ControllerBase
{
    private readonly IReportService _service;

    public ReportsController(IReportService service)
    {
        _service = service;
    }

    [HttpGet("sales")]
    [Authorize(Roles = "Administrator,Manager,Cashier")]
    public async Task<ActionResult<List<SalesReportRow>>> Sales(
        [FromQuery] DateTime from,
        [FromQuery] DateTime to,
        [FromQuery] string groupBy = "day")
    {
        var result = await _service.GetSalesReportAsync(from, to, groupBy);
        return Ok(result);
    }

    [HttpGet("repeat-customers")]
    [Authorize(Roles = "Administrator,Manager")]
    public async Task<ActionResult<List<TopCustomerResponse>>> RepeatCustomers(
        [FromQuery] DateTime from,
        [FromQuery] DateTime to,
        [FromQuery] int limit = 100)
    {
        if (limit < 1 || limit > 500) limit = 100;
        var result = await _service.GetRepeatCustomersAsync(from, to, limit);
        return Ok(result);
    }

    [HttpGet("top-customers")]
    [Authorize(Roles = "Administrator,Manager")]
    public async Task<ActionResult<List<TopCustomerResponse>>> TopCustomers(
        [FromQuery] DateTime from,
        [FromQuery] DateTime to,
        [FromQuery] int limit = 10)
    {
        if (limit < 1 || limit > 100) limit = 10;
        var result = await _service.GetTopCustomersAsync(from, to, limit);
        return Ok(result);
    }

    [HttpGet("top-products")]
    [Authorize(Roles = "Administrator,Manager,Cashier")]
    public async Task<ActionResult<List<TopProductResponse>>> TopProducts(
        [FromQuery] DateTime from,
        [FromQuery] DateTime to,
        [FromQuery] int limit = 10)
    {
        if (limit < 1 || limit > 100) limit = 10;
        var result = await _service.GetTopProductsAsync(from, to, limit);
        return Ok(result);
    }

    [HttpGet("sales-by-category")]
    [Authorize(Roles = "Administrator,Manager,Cashier")]
    public async Task<ActionResult<List<SalesByCategoryResponse>>> SalesByCategory(
        [FromQuery] DateTime from, [FromQuery] DateTime to)
    {
        var result = await _service.GetSalesByCategoryAsync(from, to);
        return Ok(result);
    }

    [HttpGet("sales-by-cashier")]
    [Authorize(Roles = "Administrator,Manager")]
    public async Task<ActionResult<List<SalesByCashierResponse>>> SalesByCashier(
        [FromQuery] DateTime from, [FromQuery] DateTime to)
    {
        var result = await _service.GetSalesByCashierAsync(from, to);
        return Ok(result);
    }

    [HttpGet("sales-by-payment-method")]
    [Authorize(Roles = "Administrator,Manager,Cashier")]
    public async Task<ActionResult<List<SalesByPaymentMethodResponse>>> SalesByPaymentMethod(
        [FromQuery] DateTime from, [FromQuery] DateTime to)
    {
        var result = await _service.GetSalesByPaymentMethodAsync(from, to);
        return Ok(result);
    }

    [HttpGet("inventory")]
    [Authorize(Roles = "Administrator,Manager,InventoryStaff")]
    public async Task<ActionResult> Inventory(
        [FromQuery] Guid? categoryId = null,
        [FromQuery] bool? lowStockOnly = null,
        [FromQuery] bool? isActive = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var (items, total) = await _service.GetStockLevelsAsync(categoryId, lowStockOnly, isActive, page, pageSize);
        return Ok(new { items, page, pageSize, totalCount = total });
    }

    [HttpGet("low-stock")]
    [Authorize(Roles = "Administrator,Manager,InventoryStaff")]
    public async Task<ActionResult<List<StockLevelResponse>>> LowStock()
    {
        var result = await _service.GetLowStockAsync();
        return Ok(result);
    }

    [HttpGet("out-of-stock")]
    [Authorize(Roles = "Administrator,Manager,InventoryStaff")]
    public async Task<ActionResult<List<StockLevelResponse>>> OutOfStock()
    {
        var result = await _service.GetOutOfStockAsync();
        return Ok(result);
    }

    [HttpGet("movements")]
    [Authorize(Roles = "Administrator,Manager,InventoryStaff")]
    public async Task<ActionResult> Movements(
        [FromQuery] Guid? productId = null,
        [FromQuery] StockMovementType? movementType = null,
        [FromQuery] DateTime? from = null,
        [FromQuery] DateTime? to = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var (items, total) = await _service.GetMovementReportAsync(productId, movementType, from, to, page, pageSize);
        return Ok(new { items, page, pageSize, totalCount = total });
    }

    [HttpGet("reconciliation")]
    [Authorize(Roles = "Administrator,Manager,InventoryStaff")]
    public async Task<ActionResult<List<ReconciliationReportRow>>> Reconciliation()
    {
        var result = await _service.GetReconciliationAsync();
        return Ok(result);
    }

    [HttpGet("purchases")]
    [Authorize(Roles = "Administrator,Manager")]
    public async Task<ActionResult> Purchases(
        [FromQuery] DateTime from,
        [FromQuery] DateTime to,
        [FromQuery] Guid? supplierId = null,
        [FromQuery] PurchaseStatus? status = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var (items, total) = await _service.GetPurchaseReportAsync(from, to, supplierId, status, page, pageSize);
        return Ok(new { items, page, pageSize, totalCount = total });
    }

    [HttpGet("purchases/summary")]
    [Authorize(Roles = "Administrator,Manager")]
    public async Task<ActionResult<PurchaseSummaryResponse>> PurchaseSummary(
        [FromQuery] DateTime from, [FromQuery] DateTime to)
    {
        var result = await _service.GetPurchaseSummaryAsync(from, to);
        return Ok(result);
    }

    [HttpGet("purchases/by-supplier")]
    [Authorize(Roles = "Administrator,Manager")]
    public async Task<ActionResult<List<PurchaseBySupplierResponse>>> PurchasesBySupplier(
        [FromQuery] DateTime from, [FromQuery] DateTime to)
    {
        var result = await _service.GetPurchasesBySupplierAsync(from, to);
        return Ok(result);
    }

    [HttpGet("purchases/receiving-history")]
    [Authorize(Roles = "Administrator,Manager")]
    public async Task<ActionResult> ReceivingHistory(
        [FromQuery] DateTime from, [FromQuery] DateTime to,
        [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var (items, total) = await _service.GetReceivingHistoryAsync(from, to, page, pageSize);
        return Ok(new { items, page, pageSize, totalCount = total });
    }

    [HttpGet("payments")]
    [Authorize(Roles = "Administrator,Manager")]
    public async Task<ActionResult<PaymentSummaryResponse>> Payments(
        [FromQuery] DateTime from, [FromQuery] DateTime to)
    {
        var result = await _service.GetPaymentSummaryAsync(from, to);
        return Ok(result);
    }

    [HttpGet("profitability")]
    [Authorize(Roles = "Administrator,Manager")]
    public async Task<ActionResult<ProfitabilityReportResponse>> Profitability(
        [FromQuery] DateTime from, [FromQuery] DateTime to)
    {
        var result = await _service.GetProfitabilityAsync(from, to);
        return Ok(result);
    }
}