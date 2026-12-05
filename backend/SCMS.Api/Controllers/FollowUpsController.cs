using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SCMS.Api.DTOs;
using SCMS.Api.Models;
using SCMS.Api.Services;
using System.Security.Claims;

namespace SCMS.Api.Controllers;

[ApiController]
[Route("api/v1/followups")]
[Authorize]
public class FollowUpsController : ControllerBase
{
    private readonly IFollowUpService _service;

    public FollowUpsController(IFollowUpService service) => _service = service;

    private Guid CurrentUserId() => Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? User.FindFirst("sub")!.Value);
    private UserRole CurrentRole() => Enum.Parse<UserRole>(User.FindFirst(ClaimTypes.Role)?.Value ?? User.FindFirst("role")!.Value, true);

    [HttpGet]
    [Authorize(Roles = "Administrator,Manager,Cashier")]
    public async Task<ActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 20, [FromQuery] Guid? customerId = null, [FromQuery] Guid? assignedToUserId = null, [FromQuery] FollowUpStatus? status = null, [FromQuery] FollowUpPriority? priority = null, [FromQuery] DateTime? from = null, [FromQuery] DateTime? to = null, [FromQuery] bool? overdue = null)
    {
        var (items, total) = await _service.GetAllAsync(page, pageSize, customerId, assignedToUserId, status, priority, from, to, overdue);
        return Ok(new { items, page, pageSize, totalCount = total });
    }

    [HttpGet("{id:guid}")]
    [Authorize(Roles = "Administrator,Manager,Cashier")]
    public async Task<ActionResult<FollowUpResponse>> GetById(Guid id)
    {
        var result = await _service.GetByIdAsync(id);
        if (result is null) return NotFound();
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Administrator,Manager")]
    public async Task<ActionResult<FollowUpResponse>> Create([FromBody] CreateFollowUpRequest request)
    {
        try
        {
            var result = await _service.CreateAsync(request, CurrentUserId());
            return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
        }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }

    [HttpPut("{id:guid}")]
    [Authorize(Roles = "Administrator,Manager")]
    public async Task<ActionResult<FollowUpResponse>> Update(Guid id, [FromBody] UpdateFollowUpRequest request)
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

    [HttpPatch("{id:guid}/complete")]
    [Authorize(Roles = "Administrator,Manager,Cashier")]
    public async Task<ActionResult<FollowUpResponse>> Complete(Guid id, [FromBody] string? notes = null)
    {
        try
        {
            var result = await _service.CompleteAsync(id, CurrentUserId(), CurrentRole(), notes);
            if (result is null) return NotFound();
            return Ok(result);
        }
        catch (UnauthorizedAccessException) { return Forbid(); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpPatch("{id:guid}/cancel")]
    [Authorize(Roles = "Administrator,Manager")]
    public async Task<ActionResult<FollowUpResponse>> Cancel(Guid id)
    {
        try
        {
            var result = await _service.CancelAsync(id, CurrentUserId(), CurrentRole());
            if (result is null) return NotFound();
            return Ok(result);
        }
        catch (UnauthorizedAccessException) { return Forbid(); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }
}