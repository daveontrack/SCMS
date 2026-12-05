using SCMS.Api.Models;

namespace SCMS.Api.DTOs;

public class CustomerActivityResponse
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public ActivityType ActivityType { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime ActivityDate { get; set; }
    public DateTime CreatedAt { get; set; }
    public Guid CreatedByUserId { get; set; }
    public string? CreatedByUserName { get; set; }
    public Guid? AssignedToUserId { get; set; }
    public string? AssignedToUserName { get; set; }
}

public class CreateCustomerActivityRequest
{
    public ActivityType ActivityType { get; set; } = ActivityType.Note;
    public string Subject { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime ActivityDate { get; set; } = DateTime.UtcNow;
    public Guid? AssignedToUserId { get; set; }
}

public class UpdateCustomerActivityRequest
{
    public ActivityType ActivityType { get; set; } = ActivityType.Note;
    public string Subject { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime ActivityDate { get; set; } = DateTime.UtcNow;
    public Guid? AssignedToUserId { get; set; }
}