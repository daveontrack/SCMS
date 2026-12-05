using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SCMS.Api.DTOs;
using SCMS.Api.Services;

namespace SCMS.Api.Controllers;

[ApiController]
[Route("api/dashboard")]
[Route("api/v1/dashboard")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly IReportService _service;

    public DashboardController(IReportService service)
    {
        _service = service;
    }

    [HttpGet("summary")]
    [Authorize(Roles = "Administrator,Manager,Cashier,InventoryStaff")]
    public async Task<ActionResult<DashboardSummaryResponse>> Summary([FromQuery] DateTime? from = null, [FromQuery] DateTime? to = null)
    {
        var result = await _service.GetDashboardSummaryAsync(from, to);
        return Ok(result);
    }

    [HttpGet("sales-trend")]
    [Authorize(Roles = "Administrator,Manager,Cashier,InventoryStaff")]
    public async Task<ActionResult<List<SalesTrendPoint>>> SalesTrend([FromQuery] int days = 7)
    {
        if (days < 1 || days > 90) days = 7;
        var result = await _service.GetSalesTrendAsync(days);
        return Ok(result);
    }

    [HttpGet("recent-sales")]
    [Authorize(Roles = "Administrator,Manager,Cashier,InventoryStaff")]
    public async Task<ActionResult<List<RecentSaleResponse>>> RecentSales([FromQuery] int limit = 5)
    {
        if (limit < 1 || limit > 50) limit = 5;
        var result = await _service.GetRecentSalesAsync(limit);
        return Ok(result);
    }

    [HttpGet("recent-purchases")]
    [Authorize(Roles = "Administrator,Manager")]
    public async Task<ActionResult<List<RecentPurchaseResponse>>> RecentPurchases([FromQuery] int limit = 5)
    {
        if (limit < 1 || limit > 50) limit = 5;
        var result = await _service.GetRecentPurchasesAsync(limit);
        return Ok(result);
    }
}