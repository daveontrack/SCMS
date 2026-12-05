using SCMS.Api.Models;

namespace SCMS.Api.DTOs;

public class CustomerFeedbackResponse
{
    public Guid Id { get; set; }
    public Guid CustomerId { get; set; }
    public FeedbackType Type { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int? Rating { get; set; }
    public FeedbackCategory Category { get; set; }
    public FeedbackStatus Status { get; set; }
    public string? ResolutionNotes { get; set; }
    public Guid? AssignedToUserId { get; set; }
    public string? AssignedToUserName { get; set; }
    public Guid CreatedByUserId { get; set; }
    public string? CreatedByUserName { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public DateTime? ResolvedAt { get; set; }
}

public class CreateFeedbackRequest
{
    public FeedbackType Type { get; set; } = FeedbackType.Feedback;
    public string Subject { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int? Rating { get; set; }
    public FeedbackCategory Category { get; set; } = FeedbackCategory.Other;
    public Guid? AssignedToUserId { get; set; }
}

public class UpdateFeedbackRequest
{
    public FeedbackType Type { get; set; } = FeedbackType.Feedback;
    public string Subject { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int? Rating { get; set; }
    public FeedbackCategory Category { get; set; } = FeedbackCategory.Other;
    public FeedbackStatus Status { get; set; } = FeedbackStatus.Open;
    public string? ResolutionNotes { get; set; }
    public Guid? AssignedToUserId { get; set; }
}