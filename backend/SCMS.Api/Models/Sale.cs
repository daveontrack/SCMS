using System.ComponentModel.DataAnnotations;

namespace SCMS.Api.Models;

public enum SaleStatus
{
    Draft = 0,
    Completed = 1,
    Cancelled = 2
}

public enum PaymentMethod
{
    Cash = 0,
    BankTransfer = 1,
    Telebirr = 2,
    Chapa = 3
}

public enum PaymentStatus
{
    Pending = 0,
    Completed = 1,
    Failed = 2
}

public class Sale
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    [StringLength(50)]
    public string SaleNumber { get; set; } = string.Empty;

    public Guid? CustomerId { get; set; }

    public Customer? Customer { get; set; }

    public Guid? DiscountId { get; set; }

    public Discount? Discount { get; set; }

    [Required]
    public SaleStatus Status { get; set; } = SaleStatus.Draft;

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal Subtotal { get; set; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal DiscountAmount { get; set; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal TaxAmount { get; set; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal TotalAmount { get; set; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal PaidAmount { get; set; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal ChangeAmount { get; set; }

    [StringLength(1000)]
    public string? Notes { get; set; }

    [Required]
    public Guid SoldByUserId { get; set; }

    public User? SoldByUser { get; set; }

    public Guid? CancelledByUserId { get; set; }

    public User? CancelledByUser { get; set; }

    [StringLength(500)]
    public string? CancellationReason { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? CompletedAt { get; set; }

    public DateTime? CancelledAt { get; set; }

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public List<SaleItem> Items { get; set; } = new();

    public List<Payment> Payments { get; set; } = new();
}

public class SaleItem
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public Guid SaleId { get; set; }

    public Sale? Sale { get; set; }

    [Required]
    public Guid ProductId { get; set; }

    public Product? Product { get; set; }

    [Required]
    [StringLength(200)]
    public string ProductNameSnapshot { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string Sku { get; set; } = string.Empty;

    [Required]
    [StringLength(20)]
    public string Unit { get; set; } = string.Empty;

    [Range(typeof(decimal), "0.001", "79228162514264337593543950335")]
    public decimal Quantity { get; set; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal UnitPrice { get; set; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal? UnitCostSnapshot { get; set; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal DiscountAmount { get; set; }

    [Range(typeof(decimal), "0", "79228162514264337593543950335")]
    public decimal LineTotal { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class Payment
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public Guid SaleId { get; set; }

    public Sale? Sale { get; set; }

    [Required]
    public PaymentMethod PaymentMethod { get; set; }

    [Range(typeof(decimal), "0.01", "79228162514264337593543950335")]
    public decimal Amount { get; set; }

    [StringLength(100)]
    public string? ReferenceNumber { get; set; }

    [Required]
    public PaymentStatus PaymentStatus { get; set; } = PaymentStatus.Completed;

    [Required]
    public Guid ReceivedByUserId { get; set; }

    public User? ReceivedByUser { get; set; }

    public DateTime PaidAt { get; set; } = DateTime.UtcNow;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [StringLength(100)]
    public string? IdempotencyKey { get; set; }
}