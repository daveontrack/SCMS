using System.ComponentModel.DataAnnotations;
using SCMS.Api.Models;

namespace SCMS.Api.DTOs;

public class CreateStockMovementRequest
{
    [Required]
    public Guid ProductId { get; set; }

    [Required]
    public StockMovementType MovementType { get; set; }

    // Positive magnitude for most types; signed allowed for StockCorrection.
    [Required]
    public decimal Quantity { get; set; }

    [StringLength(50)]
    public string? ReferenceType { get; set; }

    public Guid? ReferenceId { get; set; }

    [StringLength(500)]
    public string? Reason { get; set; }

    [StringLength(1000)]
    public string? Notes { get; set; }
}

public class ReverseStockMovementRequest
{
    [Required]
    [StringLength(500, MinimumLength = 3)]
    public string Reason { get; set; } = string.Empty;
}

public class SetLowStockThresholdRequest
{
    // null clears the threshold.
    public decimal? LowStockThreshold { get; set; }
}

public class StockResponse
{
    public Guid ProductId { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal CurrentStock { get; set; }
    public decimal? LowStockThreshold { get; set; }
    public bool IsLowStock { get; set; }
    public bool IsActive { get; set; }
}

public class StockMovementResponse
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public StockMovementType MovementType { get; set; }
    public decimal QuantityChange { get; set; }
    public string? ReferenceType { get; set; }
    public Guid? ReferenceId { get; set; }
    public string? Reason { get; set; }
    public string? Notes { get; set; }
    public Guid PerformedByUserId { get; set; }
    public string? PerformedByName { get; set; }
    public Guid? ReversesMovementId { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ReconciliationResponse
{
    public Guid ProductId { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal LedgerBalance { get; set; }
    public decimal CachedBalance { get; set; }
    public decimal Difference { get; set; }
    public string Status { get; set; } = string.Empty;
}
