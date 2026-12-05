using System.ComponentModel.DataAnnotations;

namespace SCMS.Api.Models;

public class AuditLog
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid? UserId { get; set; }

    [StringLength(100)]
    public string? Username { get; set; }

    [Required]
    [StringLength(100)]
    public string Action { get; set; } = string.Empty;

    [Required]
    [StringLength(100)]
    public string EntityType { get; set; } = string.Empty;

    [StringLength(100)]
    public string? EntityId { get; set; }

    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    public bool Success { get; set; } = true;

    [StringLength(100)]
    public string? RequestId { get; set; }

    [StringLength(50)]
    public string? IpAddress { get; set; }

    // Stored as jsonb
    public string? Metadata { get; set; }
}