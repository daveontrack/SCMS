using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SCMS.Api.DTOs;
using SCMS.Api.Services;

namespace SCMS.Api.Controllers;

[ApiController]
[Route("api/v1/customers/{customerId:guid}/loyalty")]
[Authorize]
public class LoyaltyController : ControllerBase
{
    private readonly ILoyaltyService _service;

    public LoyaltyController(ILoyaltyService service) => _service = service;

    [HttpGet]
    [Authorize(Roles = "Administrator,Manager,Cashier")]
    public async Task<ActionResult<LoyaltySummaryResponse>> GetSummary(Guid customerId)
    {
        var result = await _service.GetSummaryAsync(customerId);
        return Ok(result);
    }

    [HttpGet("transactions")]
    [Authorize(Roles = "Administrator,Manager,Cashier")]
    public async Task<ActionResult> GetTransactions(Guid customerId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        var (items, total) = await _service.GetTransactionsAsync(customerId, page, pageSize);
        return Ok(new { items, page, pageSize, totalCount = total });
    }
}