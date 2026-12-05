using System.ComponentModel.DataAnnotations;

namespace SCMS.Api.Models;

public class CustomerFeedback
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid CustomerId { get; set; }
    public Customer? Customer { get; set; }

    public FeedbackType Type { get; set; } = FeedbackType.Feedback;

    [Required]
    [StringLength(200)]
    public string Subject { get; set; } = string.Empty;

    [Required]
    [StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    public int? Rating { get; set; }

    public FeedbackCategory Category { get; set; } = FeedbackCategory.Other;

    public FeedbackStatus Status { get; set; } = FeedbackStatus.Open;

    [StringLength(2000)]
    public string? ResolutionNotes { get; set; }

    public Guid? AssignedToUserId { get; set; }
    public User? AssignedToUser { get; set; }

    public Guid CreatedByUserId { get; set; }
    public User? CreatedByUser { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ResolvedAt { get; set; }
}