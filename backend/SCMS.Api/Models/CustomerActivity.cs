using System.ComponentModel.DataAnnotations;

namespace SCMS.Api.Models;

public class CustomerActivity
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid CustomerId { get; set; }

    public ActivityType ActivityType { get; set; } = ActivityType.Note;

    [Required]
    [StringLength(200, MinimumLength = 1)]
    public string Subject { get; set; } = string.Empty;

    [StringLength(2000)]
    public string? Description { get; set; }

    public DateTime ActivityDate { get; set; } = DateTime.UtcNow;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Guid CreatedByUserId { get; set; }

    public Guid? AssignedToUserId { get; set; }

    public Customer? Customer { get; set; }
    public User? CreatedByUser { get; set; }
    public User? AssignedToUser { get; set; }
}