using SCMS.Api.Models;

namespace SCMS.Api.DTOs;

// Dashboard
public class DashboardSummaryResponse
{
    public DateTime From { get; set; }
    public DateTime To { get; set; }
    public decimal TodaySalesRevenue { get; set; }
    public int TodayCompletedSalesCount { get; set; }
    public int TotalProducts { get; set; }
    public int TotalCustomers { get; set; }
    public int TotalSuppliers { get; set; }
    public int LowStockCount { get; set; }
    public int OutOfStockCount { get; set; }
    public decimal CurrentInventoryValue { get; set; }
    public List<RecentSaleResponse> RecentSales { get; set; } = new();
    public List<RecentPurchaseResponse> RecentPurchases { get; set; } = new();
    public List<SalesTrendPoint> SalesTrend { get; set; } = new();
    public List<PurchaseTrendPoint> PurchaseTrend { get; set; } = new();
    public List<PaymentMethodSummary> PaymentMethodSummary { get; set; } = new();
}

public class RecentSaleResponse
{
    public Guid Id { get; set; }
    public string SaleNumber { get; set; } = string.Empty;
    public DateTime? CompletedAt { get; set; }
    public decimal TotalAmount { get; set; }
    public string? SoldByName { get; set; }
}

public class RecentPurchaseResponse
{
    public Guid Id { get; set; }
    public string PurchaseNumber { get; set; } = string.Empty;
    public PurchaseStatus Status { get; set; }
    public decimal TotalAmount { get; set; }
    public string? SupplierName { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class SalesTrendPoint
{
    public DateTime Date { get; set; }
    public string Label { get; set; } = string.Empty;
    public decimal Revenue { get; set; }
    public int TransactionCount { get; set; }
}

public class PurchaseTrendPoint
{
    public DateTime Date { get; set; }
    public string Label { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public int Count { get; set; }
}

public class PaymentMethodSummary
{
    public PaymentMethod PaymentMethod { get; set; }
    public decimal TotalAmount { get; set; }
    public int Count { get; set; }
}

// Sales reports
public class SalesReportRow
{
    public string Period { get; set; } = string.Empty;
    public DateTime PeriodStart { get; set; }
    public decimal Revenue { get; set; }
    public int TransactionCount { get; set; }
    public decimal AverageSaleValue { get; set; }
    public decimal CancelledRevenue { get; set; }
    public int CancelledCount { get; set; }
}

public class TopProductResponse
{
    public Guid ProductId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Sku { get; set; } = string.Empty;
    public decimal QuantitySold { get; set; }
    public decimal Revenue { get; set; }
}

public class TopCustomerResponse
{
    public Guid CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public decimal TotalRevenue { get; set; }
    public int SalesCount { get; set; }
    public DateTime? LastSaleDate { get; set; }
}

public class SalesByCategoryResponse
{
    public Guid? CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public decimal Revenue { get; set; }
    public int TransactionCount { get; set; }
    public decimal QuantitySold { get; set; }
}

public class SalesByCashierResponse
{
    public Guid UserId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public decimal Revenue { get; set; }
    public int TransactionCount { get; set; }
    public decimal AverageSaleValue { get; set; }
}

public class SalesByPaymentMethodResponse
{
    public PaymentMethod PaymentMethod { get; set; }
    public decimal TotalAmount { get; set; }
    public int Count { get; set; }
}

// Inventory reports
public class StockLevelResponse
{
    public Guid ProductId { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? CategoryName { get; set; }
    public string Unit { get; set; } = string.Empty;
    public decimal CurrentStock { get; set; }
    public decimal? LowStockThreshold { get; set; }
    public bool IsLowStock { get; set; }
    public bool IsActive { get; set; }
    public decimal CostPrice { get; set; }
    public decimal EstimatedValue { get; set; }
}

public class MovementReportRow
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public StockMovementType MovementType { get; set; }
    public decimal QuantityChange { get; set; }
    public string? ReferenceType { get; set; }
    public Guid? ReferenceId { get; set; }
    public string? Reason { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ReconciliationReportRow
{
    public Guid ProductId { get; set; }
    public string Sku { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal LedgerBalance { get; set; }
    public decimal CachedBalance { get; set; }
    public decimal Difference { get; set; }
    public string Status { get; set; } = string.Empty;
}

// Purchase reports
public class PurchaseSummaryResponse
{
    public int TotalPurchases { get; set; }
    public int DraftCount { get; set; }
    public int OrderedCount { get; set; }
    public int PartiallyReceivedCount { get; set; }
    public int ReceivedCount { get; set; }
    public int CancelledCount { get; set; }
    public decimal TotalSpending { get; set; }
    public decimal ReceivedSpending { get; set; }
    public decimal OutstandingQuantity { get; set; }
}

public class PurchaseBySupplierResponse
{
    public Guid SupplierId { get; set; }
    public string SupplierName { get; set; } = string.Empty;
    public int PurchaseCount { get; set; }
    public decimal TotalAmount { get; set; }
    public decimal ReceivedAmount { get; set; }
}

public class PurchaseReportRow
{
    public Guid Id { get; set; }
    public string PurchaseNumber { get; set; } = string.Empty;
    public string? SupplierName { get; set; }
    public PurchaseStatus Status { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTime PurchaseDate { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ReceivingHistoryResponse
{
    public Guid Id { get; set; }
    public string ReceivingNumber { get; set; } = string.Empty;
    public Guid PurchaseId { get; set; }
    public string? PurchaseNumber { get; set; }
    public DateTime ReceivedAt { get; set; }
    public Guid ReceivedByUserId { get; set; }
    public int ItemCount { get; set; }
    public decimal TotalQuantity { get; set; }
}

// Financial
public class ProfitabilityReportResponse
{
    public DateTime From { get; set; }
    public DateTime To { get; set; }
    public decimal Revenue { get; set; }
    public decimal CostOfGoodsSold { get; set; }
    public decimal GrossProfit { get; set; }
    public decimal GrossMargin { get; set; }
}

public class PaymentSummaryResponse
{
    public DateTime From { get; set; }
    public DateTime To { get; set; }
    public decimal TotalCollected { get; set; }
    public decimal CashCollected { get; set; }
    public decimal BankTransferCollected { get; set; }
    public decimal TelebirrRecorded { get; set; }
    public decimal ChapaRecorded { get; set; }
    public List<SalesByPaymentMethodResponse> ByMethod { get; set; } = new();
    public decimal SalesRevenue { get; set; }
    public decimal PurchaseSpending { get; set; }
    public decimal EstimatedGrossProfit { get; set; }
}