using System.ComponentModel.DataAnnotations;
using SCMS.Api.Models;

namespace SCMS.Api.DTOs;

public class CreateSaleRequest
{
    public Guid? CustomerId { get; set; }

    [StringLength(1000)]
    public string? Notes { get; set; }
}

public class UpdateSaleRequest
{
    public Guid? CustomerId { get; set; }

    [StringLength(1000)]
    public string? Notes { get; set; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal? DiscountAmount { get; set; }

    public Guid? DiscountId { get; set; }
}

public class AddSaleItemRequest
{
    [Required]
    public Guid ProductId { get; set; }

    [Range(typeof(decimal), "0.001", "79228162514264337593543950335")]
    public decimal Quantity { get; set; }
}

public class CreatePaymentRequest
{
    [Required]
    public PaymentMethod PaymentMethod { get; set; }

    [Range(typeof(decimal), "0.01", "79228162514264337593543950335")]
    public decimal Amount { get; set; }

    [StringLength(100)]
    public string? ReferenceNumber { get; set; }

    [StringLength(100)]
    public string? IdempotencyKey { get; set; }
}

public class CancelSaleRequest
{
    [Required]
    [StringLength(500, MinimumLength = 1)]
    public string Reason { get; set; } = string.Empty;
}

public class SaleItemResponse
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public string ProductNameSnapshot { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal? UnitCostSnapshot { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal LineTotal { get; set; }
}

public class PaymentResponse
{
    public Guid Id { get; set; }
    public PaymentMethod PaymentMethod { get; set; }
    public decimal Amount { get; set; }
    public string? ReferenceNumber { get; set; }
    public PaymentStatus PaymentStatus { get; set; }
    public Guid ReceivedByUserId { get; set; }
    public DateTime PaidAt { get; set; }

    public string? IdempotencyKey { get; set; }
}

public class SaleResponse
{
    public Guid Id { get; set; }
    public string SaleNumber { get; set; } = string.Empty;
    public Guid? CustomerId { get; set; }
    public string? CustomerName { get; set; }
    public SaleStatus Status { get; set; }
    public decimal Subtotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal ChangeAmount { get; set; }
    public string? Notes { get; set; }
    public Guid SoldByUserId { get; set; }
    public Guid? CancelledByUserId { get; set; }
    public string? CancellationReason { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public DateTime? CancelledAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<SaleItemResponse> Items { get; set; } = new();
    public List<PaymentResponse> Payments { get; set; } = new();
}

public class ReceiptResponse
{
    public string SaleNumber { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string? CustomerName { get; set; }
    public List<SaleItemResponse> Items { get; set; } = new();
    public decimal Subtotal { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal TaxAmount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal PaidAmount { get; set; }
    public decimal ChangeAmount { get; set; }
    public List<PaymentResponse> Payments { get; set; } = new();
}