using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SCMS.Api.DTOs;
using SCMS.Api.Models;
using SCMS.Api.Services;

namespace SCMS.Api.Controllers;

[ApiController]
[Route("api/suppliers")]
[Route("api/v1/suppliers")]
[Authorize]
public class SuppliersController : ControllerBase
{
    private readonly ISupplierService _service;

    public SuppliersController(ISupplierService service)
    {
        _service = service;
    }

    [HttpGet]
    [Authorize(Roles = "Administrator,Manager,InventoryStaff")]
    public async Task<ActionResult> GetAll(
        [FromQuery] string? search = null,
        [FromQuery] bool? isActive = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        var (items, total) = await _service.GetAllAsync(search, isActive, page, pageSize);
        return Ok(new
        {
            items = items.Select(Map),
            page,
            pageSize,
            totalCount = total
        });
    }

    [HttpGet("{id:guid}")]
    [Authorize(Roles = "Administrator,Manager,InventoryStaff")]
    public async Task<ActionResult<SupplierResponse>> GetById(Guid id)
    {
        var supplier = await _service.GetByIdAsync(id);
        if (supplier is null)
        {
            return NotFound();
        }
        return Ok(Map(supplier));
    }

    [HttpPost]
    [Authorize(Roles = "Administrator,Manager")]
    public async Task<ActionResult<SupplierResponse>> Create([FromBody] CreateSupplierRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var supplier = await _service.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = supplier.Id }, Map(supplier));
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Administrator,Manager")]
    public async Task<ActionResult<SupplierResponse>> Update(Guid id, [FromBody] UpdateSupplierRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        try
        {
            var supplier = await _service.UpdateAsync(id, request);
            if (supplier is null)
            {
                return NotFound();
            }
            return Ok(Map(supplier));
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
    }

    [HttpPatch("{id:guid}/deactivate")]
    [Authorize(Roles = "Administrator,Manager")]
    public async Task<IActionResult> Deactivate(Guid id)
    {
        var ok = await _service.DeactivateAsync(id);
        return ok ? NoContent() : NotFound();
    }

    private static SupplierResponse Map(Supplier s) => new()
    {
        Id = s.Id,
        Name = s.Name,
        ContactPerson = s.ContactPerson,
        Phone = s.Phone,
        Email = s.Email,
        Address = s.Address,
        Notes = s.Notes,
        IsActive = s.IsActive,
        CreatedAt = s.CreatedAt,
        UpdatedAt = s.UpdatedAt
    };
}
