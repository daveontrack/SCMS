using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SCMS.Api.DTOs;
using SCMS.Api.Models;
using SCMS.Api.Services;

namespace SCMS.Api.Controllers;

[ApiController]
[Route("api/purchases")]
[Route("api/v1/purchases")]
[Authorize]
public class PurchasesController : ControllerBase
{
    private readonly IPurchaseService _service;

    public PurchasesController(IPurchaseService service)
    {
        _service = service;
    }

    private Guid? GetUserId()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        return Guid.TryParse(claim, out var id) ? id : null;
    }

    [HttpGet]
    [Authorize(Roles = "Administrator,Manager,InventoryStaff,Cashier")]
    public async Task<ActionResult> GetAll(
        [FromQuery] PurchaseStatus? status = null,
        [FromQuery] Guid? supplierId = null,
        [FromQuery] DateTime? from = null,
        [FromQuery] DateTime? to = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var (items, total) = await _service.GetAllAsync(status, supplierId, from, to, page, pageSize);
        return Ok(new { items = items.Select(Map), page, pageSize, totalCount = total });
    }

    [HttpGet("{id:guid}")]
    [Authorize(Roles = "Administrator,Manager,InventoryStaff,Cashier")]
    public async Task<ActionResult<PurchaseOrderResponse>> GetById(Guid id)
    {
        var po = await _service.GetByIdAsync(id);
        if (po is null) return NotFound();
        return Ok(Map(po));
    }

    [HttpPost]
    [Authorize(Roles = "Administrator,Manager")]
    public async Task<ActionResult<PurchaseOrderResponse>> Create([FromBody] CreatePurchaseOrderRequest request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var userId = GetUserId();
        if (userId is null) return Unauthorized();

        try
        {
            var po = await _service.CreateAsync(request, userId.Value);
            var reloaded = await _service.GetByIdAsync(po.Id);
            return CreatedAtAction(nameof(GetById), new { id = po.Id }, Map(reloaded!));
        }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Administrator,Manager")]
    public async Task<ActionResult<PurchaseOrderResponse>> Update(Guid id, [FromBody] UpdatePurchaseOrderRequest request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        try
        {
            var po = await _service.UpdateAsync(id, request);
            if (po is null) return NotFound();
            return Ok(Map(po));
        }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
    }

    [HttpPost("{id:guid}/order")]
    [Authorize(Roles = "Administrator,Manager")]
    public async Task<ActionResult<PurchaseOrderResponse>> Order(Guid id)
    {
        try
        {
            var po = await _service.OrderAsync(id);
            return Ok(Map(po));
        }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
    }

    [HttpPost("{id:guid}/receive")]
    [Authorize(Roles = "Administrator,Manager,InventoryStaff")]
    public async Task<ActionResult<PurchaseOrderResponse>> Receive(Guid id, [FromBody] ReceivePurchaseRequest request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var userId = GetUserId();
        if (userId is null) return Unauthorized();

        try
        {
            var po = await _service.ReceiveAsync(id, request, userId.Value);
            return Ok(Map(po));
        }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
    }

    [HttpPost("{id:guid}/cancel")]
    [Authorize(Roles = "Administrator,Manager")]
    public async Task<IActionResult> Cancel(Guid id)
    {
        try
        {
            var ok = await _service.CancelAsync(id);
            if (!ok) return NotFound();
            return NoContent();
        }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
    }

    [HttpGet("{id:guid}/receivings")]
    [Authorize(Roles = "Administrator,Manager,InventoryStaff,Cashier")]
    public async Task<ActionResult> GetReceivings(Guid id)
    {
        var list = await _service.GetReceivingsAsync(id);
        return Ok(list.Select(MapReceiving));
    }

    private static PurchaseOrderResponse Map(PurchaseOrder p) => new()
    {
        Id = p.Id,
        PurchaseNumber = p.PurchaseNumber,
        SupplierId = p.SupplierId,
        SupplierName = p.Supplier?.Name,
        Status = p.Status,
        PurchaseDate = p.PurchaseDate,
        ExpectedDeliveryDate = p.ExpectedDeliveryDate,
        SupplierInvoiceNumber = p.SupplierInvoiceNumber,
        Reference = p.Reference,
        Notes = p.Notes,
        Subtotal = p.Subtotal,
        DiscountAmount = p.DiscountAmount,
        TotalAmount = p.TotalAmount,
        CreatedByUserId = p.CreatedByUserId,
        CreatedAt = p.CreatedAt,
        UpdatedAt = p.UpdatedAt,
        Items = p.Items.Select(i => new PurchaseOrderItemResponse
        {
            Id = i.Id,
            ProductId = i.ProductId,
            ProductName = i.Product?.Name,
            Sku = i.Product?.Sku,
            OrderedQuantity = i.OrderedQuantity,
            ReceivedQuantity = i.ReceivedQuantity,
            RemainingQuantity = i.OrderedQuantity - i.ReceivedQuantity,
            UnitCost = i.UnitCost,
            LineTotal = i.LineTotal
        }).ToList(),
        Receivings = p.Receivings.Select(MapReceiving).ToList()
    };

    private static PurchaseReceivingResponse MapReceiving(PurchaseReceiving r) => new()
    {
        Id = r.Id,
        ReceivingNumber = r.ReceivingNumber,
        PurchaseId = r.PurchaseId,
        ReceivedAt = r.ReceivedAt,
        SupplierDeliveryReference = r.SupplierDeliveryReference,
        Notes = r.Notes,
        ReceivedByUserId = r.ReceivedByUserId,
        Items = r.Items.Select(i => new PurchaseReceivingItemResponse
        {
            Id = i.Id,
            PurchaseItemId = i.PurchaseItemId,
            QuantityReceived = i.QuantityReceived,
            UnitCostSnapshot = i.UnitCostSnapshot,
            InventoryMovementId = i.InventoryMovementId
        }).ToList()
    };
}