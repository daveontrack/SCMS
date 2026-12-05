using SCMS.Api.DTOs;
using SCMS.Api.Models;

namespace SCMS.Api.Services;

public interface IInventoryService
{
    Task<StockResponse?> GetStockAsync(Guid productId);
    Task<(List<StockResponse> Items, int TotalCount)> GetStockListAsync(
        Guid? categoryId = null,
        bool? lowStockOnly = null,
        bool? isActive = null,
        int page = 1,
        int pageSize = 20);

    Task<(List<StockMovementResponse> Items, int TotalCount)> GetMovementsAsync(
        Guid? productId = null,
        StockMovementType? movementType = null,
        DateTime? from = null,
        DateTime? to = null,
        Guid? performedBy = null,
        int page = 1,
        int pageSize = 20);

    Task<StockMovementResponse> RecordMovementAsync(CreateStockMovementRequest request, Guid performedByUserId);
    Task<StockMovementResponse> ReverseMovementAsync(Guid movementId, string reason, Guid performedByUserId);
    Task<StockResponse> SetLowStockThresholdAsync(Guid productId, decimal? threshold);
    Task<List<StockResponse>> GetLowStockAsync();
    Task<List<ReconciliationResponse>> ReconcileAsync();
}
