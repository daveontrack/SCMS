using System.ComponentModel.DataAnnotations;
using SCMS.Api.Models;

namespace SCMS.Api.DTOs;

public class CreatePurchaseOrderRequest
{
    [Required]
    public Guid SupplierId { get; set; }

    public DateTime? ExpectedDeliveryDate { get; set; }

    [StringLength(100)]
    public string? InvoiceNumber { get; set; }

    [StringLength(100)]
    public string? Reference { get; set; }

    [StringLength(1000)]
    public string? Notes { get; set; }

    [Required]
    [MinLength(1)]
    public List<CreatePurchaseOrderItemRequest> Items { get; set; } = new();
}

public class CreatePurchaseOrderItemRequest
{
    [Required]
    public Guid ProductId { get; set; }

    [Range(typeof(decimal), "0.001", "79228162514264337593543950335")]
    public decimal Quantity { get; set; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal UnitCost { get; set; }
}

public class UpdatePurchaseOrderRequest
{
    public DateTime? ExpectedDeliveryDate { get; set; }

    [StringLength(100)]
    public string? SupplierInvoiceNumber { get; set; }

    [StringLength(100)]
    public string? Reference { get; set; }

    [StringLength(1000)]
    public string? Notes { get; set; }

    public decimal? DiscountAmount { get; set; }
}

public class ReceivePurchaseRequest
{
    [Required]
    [MinLength(1)]
    public List<ReceivePurchaseItemRequest> Items { get; set; } = new();
}

public class ReceivePurchaseItemRequest
{
    [Required]
    public Guid ProductId { get; set; }

    [Range(typeof(decimal), "0.001", "79228162514264337593543950335")]
    public decimal Quantity { get; set; }
}

public class PurchaseOrderItemResponse
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public string? ProductName { get; set; }
    public string? Sku { get; set; }
    public decimal OrderedQuantity { get; set; }
    public decimal ReceivedQuantity { get; set; }
    public decimal RemainingQuantity { get; set; }
    public decimal UnitCost { get; set; }
    public decimal LineTotal { get; set; }
}

public class PurchaseReceivingResponse
{
    public Guid Id { get; set; }
    public string ReceivingNumber { get; set; } = string.Empty;
    public Guid PurchaseId { get; set; }
    public DateTime ReceivedAt { get; set; }
    public string? SupplierDeliveryReference { get; set; }
    public string? Notes { get; set; }
    public Guid ReceivedByUserId { get; set; }
    public List<PurchaseReceivingItemResponse> Items { get; set; } = new();
}

public class PurchaseReceivingItemResponse
{
    public Guid Id { get; set; }
    public Guid PurchaseItemId { get; set; }
    public decimal QuantityReceived { get; set; }
    public decimal UnitCostSnapshot { get; set; }
    public Guid? InventoryMovementId { get; set; }
}

public class PurchaseOrderResponse
{
    public Guid Id { get; set; }
    public string PurchaseNumber { get; set; } = string.Empty;
    public Guid SupplierId { get; set; }
    public string? SupplierName { get; set; }
    public PurchaseStatus Status { get; set; }
    public DateTime PurchaseDate { get; set; }
    public DateTime? ExpectedDeliveryDate { get; set; }
    public string? SupplierInvoiceNumber { get; set; }
    public string? Reference { get; set; }
    public string? Notes { get; set; }
    public decimal Subtotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public Guid CreatedByUserId { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<PurchaseOrderItemResponse> Items { get; set; } = new();
    public List<PurchaseReceivingResponse> Receivings { get; set; } = new();
}