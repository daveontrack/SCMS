using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SCMS.Api.DTOs;
using SCMS.Api.Models;
using SCMS.Api.Services;

namespace SCMS.Api.Controllers;

[ApiController]
[Route("api/sales")]
[Route("api/v1/sales")]
[Authorize]
public class SalesController : ControllerBase
{
    private readonly ISaleService _service;

    public SalesController(ISaleService service)
    {
        _service = service;
    }

    private Guid? GetUserId()
    {
        var claim = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        return Guid.TryParse(claim, out var id) ? id : null;
    }

    [HttpGet]
    [Authorize(Roles = "Administrator,Manager,Cashier,InventoryStaff")]
    public async Task<ActionResult> GetAll(
        [FromQuery] SaleStatus? status = null,
        [FromQuery] Guid? customerId = null,
        [FromQuery] string? saleNumber = null,
        [FromQuery] DateTime? from = null,
        [FromQuery] DateTime? to = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var (items, total) = await _service.GetAllAsync(status, customerId, saleNumber, from, to, page, pageSize);
        return Ok(new { items = items.Select(Map), page, pageSize, totalCount = total });
    }

    [HttpGet("{id:guid}")]
    [Authorize(Roles = "Administrator,Manager,Cashier,InventoryStaff")]
    public async Task<ActionResult<SaleResponse>> GetById(Guid id)
    {
        var sale = await _service.GetByIdAsync(id);
        if (sale is null) return NotFound();
        return Ok(Map(sale));
    }

    [HttpPost]
    [Authorize(Roles = "Administrator,Manager,Cashier")]
    public async Task<ActionResult<SaleResponse>> Create([FromBody] CreateSaleRequest request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var userId = GetUserId();
        if (userId is null) return Unauthorized();
        try
        {
            var sale = await _service.CreateAsync(request, userId.Value);
            return CreatedAtAction(nameof(GetById), new { id = sale.Id }, Map(sale));
        }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Administrator,Manager,Cashier")]
    public async Task<ActionResult<SaleResponse>> Update(Guid id, [FromBody] UpdateSaleRequest request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        try
        {
            var sale = await _service.UpdateAsync(id, request);
            if (sale is null) return NotFound();
            return Ok(Map(sale));
        }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
    }

    [HttpPost("{id:guid}/items")]
    [Authorize(Roles = "Administrator,Manager,Cashier")]
    public async Task<ActionResult<SaleItemResponse>> AddItem(Guid id, [FromBody] AddSaleItemRequest request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        try
        {
            var item = await _service.AddItemAsync(id, request);
            return Ok(new SaleItemResponse
            {
                Id = item.Id,
                ProductId = item.ProductId,
                ProductNameSnapshot = item.ProductNameSnapshot,
                Sku = item.Sku,
                Unit = item.Unit,
                Quantity = item.Quantity,
                UnitPrice = item.UnitPrice,
                UnitCostSnapshot = item.UnitCostSnapshot,
                DiscountAmount = item.DiscountAmount,
                LineTotal = item.LineTotal
            });
        }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
    }

    [HttpDelete("{id:guid}/items/{itemId:guid}")]
    [Authorize(Roles = "Administrator,Manager,Cashier")]
    public async Task<IActionResult> RemoveItem(Guid id, Guid itemId)
    {
        try
        {
            var ok = await _service.RemoveItemAsync(id, itemId);
            if (!ok) return NotFound();
            return NoContent();
        }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
    }

    [HttpPost("{id:guid}/payments")]
    [Authorize(Roles = "Administrator,Manager,Cashier")]
    public async Task<ActionResult<PaymentResponse>> AddPayment(Guid id, [FromBody] CreatePaymentRequest request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var userId = GetUserId();
        if (userId is null) return Unauthorized();
        try
        {
            var payment = await _service.AddPaymentAsync(id, request, userId.Value);
            return Ok(MapPayment(payment));
        }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
    }

    [HttpGet("{id:guid}/payments")]
    [Authorize(Roles = "Administrator,Manager,Cashier,InventoryStaff")]
    public async Task<ActionResult> GetPayments(Guid id)
    {
        var sale = await _service.GetByIdAsync(id);
        if (sale is null) return NotFound();
        return Ok(sale.Payments.Select(MapPayment));
    }

    [HttpPost("{id:guid}/complete")]
    [Authorize(Roles = "Administrator,Manager,Cashier")]
    public async Task<ActionResult<SaleResponse>> Complete(Guid id)
    {
        var userId = GetUserId();
        if (userId is null) return Unauthorized();
        try
        {
            var sale = await _service.CompleteAsync(id, userId.Value);
            return Ok(Map(sale));
        }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
    }

    [HttpPost("{id:guid}/cancel")]
    [Authorize(Roles = "Administrator,Manager")]
    public async Task<ActionResult<SaleResponse>> Cancel(Guid id, [FromBody] CancelSaleRequest request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        var userId = GetUserId();
        if (userId is null) return Unauthorized();
        try
        {
            var sale = await _service.CancelAsync(id, request, userId.Value);
            return Ok(Map(sale));
        }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return Conflict(new { message = ex.Message }); }
    }

    [HttpGet("{id:guid}/receipt")]
    [Authorize(Roles = "Administrator,Manager,Cashier,InventoryStaff")]
    public async Task<ActionResult<ReceiptResponse>> Receipt(Guid id)
    {
        var sale = await _service.GetByIdAsync(id);
        if (sale is null) return NotFound();
        return Ok(new ReceiptResponse
        {
            SaleNumber = sale.SaleNumber,
            CreatedAt = sale.CreatedAt,
            CompletedAt = sale.CompletedAt,
            CustomerName = sale.Customer?.Name,
            Items = sale.Items.Select(i => new SaleItemResponse
            {
                Id = i.Id,
                ProductId = i.ProductId,
                ProductNameSnapshot = i.ProductNameSnapshot,
                Sku = i.Sku,
                Unit = i.Unit,
                Quantity = i.Quantity,
                UnitPrice = i.UnitPrice,
                UnitCostSnapshot = i.UnitCostSnapshot,
                DiscountAmount = i.DiscountAmount,
                LineTotal = i.LineTotal
            }).ToList(),
            Subtotal = sale.Subtotal,
            DiscountAmount = sale.DiscountAmount,
            TaxAmount = sale.TaxAmount,
            TotalAmount = sale.TotalAmount,
            PaidAmount = sale.PaidAmount,
            ChangeAmount = sale.ChangeAmount,
            Payments = sale.Payments.Select(MapPayment).ToList()
        });
    }

    private static SaleResponse Map(Sale s) => new()
    {
        Id = s.Id,
        SaleNumber = s.SaleNumber,
        CustomerId = s.CustomerId,
        CustomerName = s.Customer?.Name,
        Status = s.Status,
        Subtotal = s.Subtotal,
        DiscountAmount = s.DiscountAmount,
        TaxAmount = s.TaxAmount,
        TotalAmount = s.TotalAmount,
        PaidAmount = s.PaidAmount,
        ChangeAmount = s.ChangeAmount,
        Notes = s.Notes,
        SoldByUserId = s.SoldByUserId,
        CancelledByUserId = s.CancelledByUserId,
        CancellationReason = s.CancellationReason,
        CreatedAt = s.CreatedAt,
        CompletedAt = s.CompletedAt,
        CancelledAt = s.CancelledAt,
        UpdatedAt = s.UpdatedAt,
        Items = s.Items.Select(i => new SaleItemResponse
        {
            Id = i.Id,
            ProductId = i.ProductId,
            ProductNameSnapshot = i.ProductNameSnapshot,
            Sku = i.Sku,
            Unit = i.Unit,
            Quantity = i.Quantity,
            UnitPrice = i.UnitPrice,
            UnitCostSnapshot = i.UnitCostSnapshot,
            DiscountAmount = i.DiscountAmount,
            LineTotal = i.LineTotal
        }).ToList(),
        Payments = s.Payments.Select(MapPayment).ToList()
    };

    private static PaymentResponse MapPayment(Payment p) => new()
    {
        Id = p.Id,
        PaymentMethod = p.PaymentMethod,
        Amount = p.Amount,
        ReferenceNumber = p.ReferenceNumber,
        PaymentStatus = p.PaymentStatus,
        ReceivedByUserId = p.ReceivedByUserId,
        PaidAt = p.PaidAt,
        IdempotencyKey = p.IdempotencyKey
    };
}