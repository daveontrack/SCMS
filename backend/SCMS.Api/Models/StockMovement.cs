using System.ComponentModel.DataAnnotations;

namespace SCMS.Api.Models;

public class StockMovement
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public Guid ProductId { get; set; }

    public Product? Product { get; set; }

    [Required]
    public StockMovementType MovementType { get; set; }

    // Signed: positive increases stock, negative decreases stock.
    [Required]
    public decimal QuantityChange { get; set; }

    [StringLength(50)]
    public string? ReferenceType { get; set; }

    public Guid? ReferenceId { get; set; }

    [StringLength(500)]
    public string? Reason { get; set; }

    [StringLength(1000)]
    public string? Notes { get; set; }

    [Required]
    public Guid PerformedByUserId { get; set; }

    public User? PerformedByUser { get; set; }

    public Guid? ReversesMovementId { get; set; }

    public StockMovement? ReversesMovement { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
