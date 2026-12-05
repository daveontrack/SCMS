using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SCMS.Api.DTOs;
using SCMS.Api.Models;
using SCMS.Api.Services;
using System.Security.Claims;

namespace SCMS.Api.Controllers;

[ApiController]
[Route("api/v1/customers/{customerId:guid}/activities")]
[Authorize]
public class CustomerActivitiesController : ControllerBase
{
    private readonly ICustomerActivityService _service;

    public CustomerActivitiesController(ICustomerActivityService service)
    {
        _service = service;
    }

    private Guid CurrentUserId()
    {
        var sub = User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub");
        return Guid.Parse(sub!);
    }

    private UserRole CurrentRole()
    {
        var roleClaim = User.FindFirstValue(ClaimTypes.Role);
        return Enum.Parse<UserRole>(roleClaim!, true);
    }

    [HttpGet]
    [Authorize(Roles = "Administrator,Manager,Cashier")]
    public async Task<ActionResult> GetAll(
        Guid customerId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        [FromQuery] ActivityType? type = null,
        [FromQuery] DateTime? from = null,
        [FromQuery] DateTime? to = null)
    {
        try
        {
            var (items, total) = await _service.GetAllAsync(customerId, page, pageSize, type, from, to);
            return Ok(new { items, page, pageSize, totalCount = total });
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpGet("{activityId:guid}")]
    [Authorize(Roles = "Administrator,Manager,Cashier")]
    public async Task<ActionResult<CustomerActivityResponse>> GetById(Guid customerId, Guid activityId)
    {
        var result = await _service.GetByIdAsync(customerId, activityId);
        if (result is null) return NotFound();
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = "Administrator,Manager,Cashier")]
    public async Task<ActionResult<CustomerActivityResponse>> Create(Guid customerId, [FromBody] CreateCustomerActivityRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Subject))
            return BadRequest(new { message = "Subject is required" });
        if (request.Subject.Length > 200)
            return BadRequest(new { message = "Subject too long" });
        if (request.Description is not null && request.Description.Length > 2000)
            return BadRequest(new { message = "Description too long" });

        try
        {
            var result = await _service.CreateAsync(customerId, CurrentUserId(), request);
            return CreatedAtAction(nameof(GetById), new { customerId, activityId = result.Id }, result);
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    [HttpPut("{activityId:guid}")]
    [Authorize(Roles = "Administrator,Manager,Cashier")]
    public async Task<ActionResult<CustomerActivityResponse>> Update(Guid customerId, Guid activityId, [FromBody] UpdateCustomerActivityRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Subject))
            return BadRequest(new { message = "Subject is required" });

        try
        {
            var result = await _service.UpdateAsync(customerId, activityId, CurrentUserId(), CurrentRole(), request);
            if (result is null) return NotFound();
            return Ok(result);
        }
        catch (UnauthorizedAccessException)
        {
            return Forbid();
        }
        catch (KeyNotFoundException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }
}