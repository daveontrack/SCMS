using System.ComponentModel.DataAnnotations;

namespace SCMS.Api.Models;

public class FollowUp
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid CustomerId { get; set; }
    public Customer? Customer { get; set; }

    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; set; }

    public Guid AssignedToUserId { get; set; }
    public User? AssignedToUser { get; set; }

    public Guid CreatedByUserId { get; set; }
    public User? CreatedByUser { get; set; }

    public DateTime DueDate { get; set; } = DateTime.UtcNow;

    public FollowUpPriority Priority { get; set; } = FollowUpPriority.Medium;

    public FollowUpStatus Status { get; set; } = FollowUpStatus.Pending;

    [StringLength(2000)]
    public string? CompletionNotes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? CompletedAt { get; set; }
    public DateTime? CancelledAt { get; set; }
}