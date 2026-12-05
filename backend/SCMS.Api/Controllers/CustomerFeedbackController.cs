using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SCMS.Api.DTOs;
using SCMS.Api.Models;
using SCMS.Api.Services;
using System.Security.Claims;

namespace SCMS.Api.Controllers;

[ApiController]
[Route("api/v1")]
[Authorize]
public class CustomerFeedbackController : ControllerBase
{
    private readonly ICustomerFeedbackService _service;

    public CustomerFeedbackController(ICustomerFeedbackService service) => _service = service;

    private Guid CurrentUserId() => Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.FindFirst("sub")!.Value);
    private UserRole CurrentRole() => Enum.Parse<UserRole>(User.FindFirst(ClaimTypes.Role)?.Value ?? User.FindFirst("role")!.Value, true);

    [HttpGet("customers/{customerId:guid}/feedback")]
    [Authorize(Roles = "Administrator,Manager,Cashier")]
    public async Task<ActionResult> GetByCustomer(Guid customerId, [FromQuery] int page = 1, [FromQuery] int pageSize = 20, [FromQuery] FeedbackType? type = null, [FromQuery] FeedbackStatus? status = null, [FromQuery] FeedbackCategory? category = null, [FromQuery] DateTime? from = null, [FromQuery] DateTime? to = null)
    {
        var (items, total) = await _service.GetByCustomerAsync(customerId, page, pageSize, type, status, category, from, to);
        return Ok(new { items, page, pageSize, totalCount = total });
    }

    [HttpPost("customers/{customerId:guid}/feedback")]
    [Authorize(Roles = "Administrator,Manager,Cashier")]
    public async Task<ActionResult<CustomerFeedbackResponse>> Create(Guid customerId, [FromBody] CreateFeedbackRequest request)
    {
        try
        {
            var result = await _service.CreateAsync(customerId, CurrentUserId(), request);
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }

    [HttpGet("feedback/{id:guid}")]
    [Authorize(Roles = "Administrator,Manager,Cashier")]
    public async Task<ActionResult<CustomerFeedbackResponse>> GetById(Guid id)
    {
        var result = await _service.GetByIdAsync(id);
        if (result is null) return NotFound();
        return Ok(result);
    }

    [HttpPut("feedback/{id:guid}")]
    [Authorize(Roles = "Administrator,Manager")]
    public async Task<ActionResult<CustomerFeedbackResponse>> Update(Guid id, [FromBody] UpdateFeedbackRequest request)
    {
        try
        {
            var result = await _service.UpdateAsync(id, CurrentUserId(), CurrentRole(), request);
            if (result is null) return NotFound();
            return Ok(result);
        }
        catch (UnauthorizedAccessException) { return Forbid(); }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }
}