using System.ComponentModel.DataAnnotations;

namespace SCMS.Api.Models;

public class PurchaseOrder
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [StringLength(50)]
    public string PurchaseNumber { get; set; } = string.Empty;

    [Required]
    public Guid SupplierId { get; set; }

    public Supplier? Supplier { get; set; }

    [Required]
    public PurchaseStatus Status { get; set; } = PurchaseStatus.Draft;

    public DateTime PurchaseDate { get; set; } = DateTime.UtcNow;

    public DateTime? ExpectedDeliveryDate { get; set; }

    [StringLength(100)]
    public string? SupplierInvoiceNumber { get; set; }

    [StringLength(100)]
    public string? Reference { get; set; }

    [StringLength(1000)]
    public string? Notes { get; set; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal Subtotal { get; set; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal DiscountAmount { get; set; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal TotalAmount { get; set; }

    [Required]
    public Guid CreatedByUserId { get; set; }

    public User? CreatedByUser { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public List<PurchaseOrderItem> Items { get; set; } = new();

    public List<PurchaseReceiving> Receivings { get; set; } = new();
}

public class PurchaseOrderItem
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public Guid PurchaseOrderId { get; set; }

    public PurchaseOrder? PurchaseOrder { get; set; }

    [Required]
    public Guid ProductId { get; set; }

    public Product? Product { get; set; }

    [Range(typeof(decimal), "0.001", "79228162514264337593543950335")]
    public decimal OrderedQuantity { get; set; }

    public decimal ReceivedQuantity { get; set; } = 0m;

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal UnitCost { get; set; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal LineTotal { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}