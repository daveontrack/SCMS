using SCMS.Api.DTOs;
using SCMS.Api.Models;

namespace SCMS.Api.Services;

public interface IReportService
{
    Task<DashboardSummaryResponse> GetDashboardSummaryAsync(DateTime? from = null, DateTime? to = null);
    Task<List<SalesTrendPoint>> GetSalesTrendAsync(int days = 7);
    Task<List<RecentSaleResponse>> GetRecentSalesAsync(int limit = 5);
    Task<List<RecentPurchaseResponse>> GetRecentPurchasesAsync(int limit = 5);

    Task<List<SalesReportRow>> GetSalesReportAsync(DateTime from, DateTime to, string groupBy = "day");
    Task<List<TopProductResponse>> GetTopProductsAsync(DateTime from, DateTime to, int limit = 10);
    Task<List<TopCustomerResponse>> GetTopCustomersAsync(DateTime from, DateTime to, int limit = 10);
    Task<List<TopCustomerResponse>> GetRepeatCustomersAsync(DateTime from, DateTime to, int limit = 100);
    Task<List<SalesByCategoryResponse>> GetSalesByCategoryAsync(DateTime from, DateTime to);
    Task<List<SalesByCashierResponse>> GetSalesByCashierAsync(DateTime from, DateTime to);
    Task<List<SalesByPaymentMethodResponse>> GetSalesByPaymentMethodAsync(DateTime from, DateTime to);

    Task<(List<StockLevelResponse> Items, int TotalCount)> GetStockLevelsAsync(Guid? categoryId = null, bool? lowStockOnly = null, bool? isActive = null, int page = 1, int pageSize = 20);
    Task<List<StockLevelResponse>> GetLowStockAsync();
    Task<List<StockLevelResponse>> GetOutOfStockAsync();
    Task<(List<MovementReportRow> Items, int TotalCount)> GetMovementReportAsync(Guid? productId = null, StockMovementType? movementType = null, DateTime? from = null, DateTime? to = null, int page = 1, int pageSize = 20);
    Task<List<ReconciliationReportRow>> GetReconciliationAsync();

    Task<PurchaseSummaryResponse> GetPurchaseSummaryAsync(DateTime from, DateTime to);
    Task<(List<PurchaseReportRow> Items, int TotalCount)> GetPurchaseReportAsync(DateTime from, DateTime to, Guid? supplierId = null, PurchaseStatus? status = null, int page = 1, int pageSize = 20);
    Task<List<PurchaseBySupplierResponse>> GetPurchasesBySupplierAsync(DateTime from, DateTime to);
    Task<(List<ReceivingHistoryResponse> Items, int TotalCount)> GetReceivingHistoryAsync(DateTime from, DateTime to, int page = 1, int pageSize = 20);

    Task<PaymentSummaryResponse> GetPaymentSummaryAsync(DateTime from, DateTime to);
    Task<ProfitabilityReportResponse> GetProfitabilityAsync(DateTime from, DateTime to);
}