using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SCMS.Api.DTOs;
using SCMS.Api.Models;
using SCMS.Api.Services;

namespace SCMS.Api.Controllers;

[ApiController]
[Route("api/customers")]
[Route("api/v1/customers")]
[Authorize(Roles = "Administrator,Manager,Cashier")]
public class CustomersController : ControllerBase
{
    private readonly ICustomerService _service;
    private readonly ISaleService _saleService;

    public CustomersController(ICustomerService service, ISaleService saleService)
    {
        _service = service;
        _saleService = saleService;
    }

    [HttpGet]
    public async Task<ActionResult> GetAll(
        [FromQuery] string? search = null,
        [FromQuery] bool? isActive = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var (items, total) = await _service.GetAllAsync(search, isActive, page, pageSize);
        var mapped = new List<CustomerResponse>();
        foreach (var c in items)
        {
            mapped.Add(await MapAsync(c));
        }
        return Ok(new { items = mapped, page, pageSize, totalCount = total });
    }

    [HttpGet("{id:guid}/sales")]
    [Authorize(Roles = "Administrator,Manager,Cashier")]
    public async Task<ActionResult> GetSales(Guid id, [FromQuery] int page = 1, [FromQuery] int pageSize = 20)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 100) pageSize = 100;
        var customer = await _service.GetByIdAsync(id);
        if (customer is null)
        {
            return NotFound();
        }

        var (items, total) = await _saleService.GetAllAsync(null, id, null, null, null, page, pageSize);
        return Ok(new { items = items.Select(MapSale), page, pageSize, totalCount = total });
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CustomerResponse>> GetById(Guid id)
    {
        var customer = await _service.GetByIdAsync(id);
        if (customer is null)
        {
            return NotFound();
        }
        return Ok(await MapAsync(customer));
    }

    [HttpPost]
    public async Task<ActionResult<CustomerResponse>> Create([FromBody] CreateCustomerRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var customer = await _service.CreateAsync(request);
        return CreatedAtAction(nameof(GetById), new { id = customer.Id }, await MapAsync(customer));
    }

    [HttpPut("{id:guid}")]
    public async Task<ActionResult<CustomerResponse>> Update(Guid id, [FromBody] UpdateCustomerRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var customer = await _service.UpdateAsync(id, request);
        if (customer is null)
        {
            return NotFound();
        }
        return Ok(await MapAsync(customer));
    }

    [HttpPatch("{id:guid}/deactivate")]
    [Authorize(Roles = "Administrator,Manager")]
    public async Task<IActionResult> Deactivate(Guid id)
    {
        var ok = await _service.DeactivateAsync(id);
        return ok ? NoContent() : NotFound();
    }

    private static SaleResponse MapSale(Sale s) => new()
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
    };

    private async Task<CustomerResponse> MapAsync(Customer c)
    {
        return new CustomerResponse
        {
            Id = c.Id,
            Name = c.Name,
            Phone = c.Phone,
            Address = c.Address,
            Notes = c.Notes,
            IsActive = c.IsActive,
            PhoneDuplicate = await _service.IsPhoneDuplicateAsync(c.Phone, c.Id),
            CreatedAt = c.CreatedAt,
            UpdatedAt = c.UpdatedAt
        };
    }
}
