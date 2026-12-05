using System.ComponentModel.DataAnnotations;

namespace SCMS.Api.Models;

public class PurchaseReceiving
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [StringLength(50)]
    public string ReceivingNumber { get; set; } = string.Empty;

    [Required]
    public Guid PurchaseId { get; set; }

    public PurchaseOrder? Purchase { get; set; }

    public DateTime ReceivedAt { get; set; } = DateTime.UtcNow;

    [StringLength(100)]
    public string? SupplierDeliveryReference { get; set; }

    [StringLength(1000)]
    public string? Notes { get; set; }

    [Required]
    public Guid ReceivedByUserId { get; set; }

    public User? ReceivedByUser { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<PurchaseReceivingItem> Items { get; set; } = new();
}

public class PurchaseReceivingItem
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public Guid PurchaseReceivingId { get; set; }

    public PurchaseReceiving? PurchaseReceiving { get; set; }

    [Required]
    public Guid PurchaseItemId { get; set; }

    public PurchaseOrderItem? PurchaseItem { get; set; }

    [Range(typeof(decimal), "0.001", "79228162514264337593543950335")]
    public decimal QuantityReceived { get; set; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal UnitCostSnapshot { get; set; }

    public Guid? InventoryMovementId { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}