using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using SCMS.Api.DTOs;
using SCMS.Api.Models;
using SCMS.Api.Services;

namespace SCMS.Api.Controllers;

[ApiController]
[Route("api/inventory")]
[Route("api/v1/inventory")]
public class InventoryController : ControllerBase
{
    private readonly IInventoryService _service;

    public InventoryController(IInventoryService service)
    {
        _service = service;
    }

    private Guid? GetUserId()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        return Guid.TryParse(claim, out var id) ? id : null;
    }

    [HttpGet("stock")]
    [Authorize]
    public async Task<ActionResult> GetStock(
        [FromQuery] Guid? productId = null,
        [FromQuery] Guid? categoryId = null,
        [FromQuery] bool? lowStock = null,
        [FromQuery] bool? isActive = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        if (productId.HasValue)
        {
            var stock = await _service.GetStockAsync(productId.Value);
            if (stock is null) return NotFound();
            return Ok(stock);
        }

        var (items, total) = await _service.GetStockListAsync(categoryId, lowStock, isActive, page, pageSize);
        return Ok(new { items, page, pageSize, totalCount = total });
    }

    [HttpGet("stock/{productId:guid}")]
    [Authorize]
    public async Task<ActionResult<StockResponse>> GetProductStock(Guid productId)
    {
        var stock = await _service.GetStockAsync(productId);
        if (stock is null) return NotFound();
        return Ok(stock);
    }

    [HttpGet("movements")]
    [Authorize(Roles = "Administrator,Manager,InventoryStaff")]
    public async Task<ActionResult> GetMovements(
        [FromQuery] Guid? productId = null,
        [FromQuery] StockMovementType? movementType = null,
        [FromQuery] DateTime? from = null,
        [FromQuery] DateTime? to = null,
        [FromQuery] Guid? performedBy = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var (items, total) = await _service.GetMovementsAsync(productId, movementType, from, to, performedBy, page, pageSize);
        return Ok(new { items, page, pageSize, totalCount = total });
    }

    [HttpGet("movements/{id:guid}")]
    [Authorize(Roles = "Administrator,Manager,InventoryStaff")]
    public async Task<ActionResult<StockMovementResponse>> GetMovement(Guid id)
    {
        var (items, _) = await _service.GetMovementsAsync(null, null, null, null, null, 1, 1000);
        var movement = items.FirstOrDefault(m => m.Id == id);
        if (movement is null) return NotFound();
        return Ok(movement);
    }

    [HttpPost("adjustments")]
    [Authorize(Roles = "Administrator,Manager,InventoryStaff")]
    public async Task<ActionResult<StockMovementResponse>> RecordAdjustment([FromBody] CreateStockMovementRequest request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var userId = GetUserId();
        if (userId is null) return Unauthorized();

        try
        {
            var result = await _service.RecordMovementAsync(request, userId.Value);
            return CreatedAtAction(nameof(GetMovement), new { id = result.Id }, result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPost("movements/{id:guid}/reverse")]
    [Authorize(Roles = "Administrator,Manager")]
    public async Task<ActionResult<StockMovementResponse>> Reverse(Guid id, [FromBody] ReverseStockMovementRequest request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var userId = GetUserId();
        if (userId is null) return Unauthorized();

        try
        {
            var result = await _service.ReverseMovementAsync(id, request.Reason, userId.Value);
            return CreatedAtAction(nameof(GetMovement), new { id = result.Id }, result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpGet("low-stock")]
    [Authorize]
    public async Task<ActionResult<List<StockResponse>>> GetLowStock()
    {
        var items = await _service.GetLowStockAsync();
        return Ok(items);
    }

    [HttpPut("thresholds/{productId:guid}")]
    [Authorize(Roles = "Administrator,Manager")]
    public async Task<ActionResult<StockResponse>> SetThreshold(Guid productId, [FromBody] SetLowStockThresholdRequest request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);

        try
        {
            var result = await _service.SetLowStockThresholdAsync(productId, request.LowStockThreshold);
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpGet("reconcile")]
    [Authorize(Roles = "Administrator,Manager")]
    public async Task<ActionResult<List<ReconciliationResponse>>> Reconcile()
    {
        var result = await _service.ReconcileAsync();
        return Ok(result);
    }
}
