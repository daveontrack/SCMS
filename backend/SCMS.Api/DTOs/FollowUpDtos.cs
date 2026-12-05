using SCMS.Api.Models;

namespace SCMS.Api.DTOs;

public class FollowUpResponse
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid AssignedToUserId { get; set; }
    public string? AssignedToUserName { get; set; }
    public Guid CreatedByUserId { get; set; }
    public string? CreatedByUserName { get; set; }
    public DateTime DueDate { get; set; }
    public FollowUpPriority Priority { get; set; }
    public FollowUpStatus Status { get; set; }
    public string? CompletionNotes { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime? CancelledAt { get; set; }
}

public class CreateFollowUpRequest
{
    public Guid CustomerId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid AssignedToUserId { get; set; }
    public DateTime DueDate { get; set; }
    public FollowUpPriority Priority { get; set; } = FollowUpPriority.Medium;
}

public class UpdateFollowUpRequest
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid AssignedToUserId { get; set; }
    public DateTime DueDate { get; set; }
    public FollowUpPriority Priority { get; set; } = FollowUpPriority.Medium;
    public FollowUpStatus Status { get; set; } = FollowUpStatus.Pending;
}