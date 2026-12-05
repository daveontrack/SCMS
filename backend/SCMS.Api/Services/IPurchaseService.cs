using SCMS.Api.DTOs;
using SCMS.Api.Models;

namespace SCMS.Api.Services;

public interface IPurchaseService
{
    Task<PurchaseOrder> CreateAsync(CreatePurchaseOrderRequest request, Guid createdByUserId);
    Task<PurchaseOrder?> GetByIdAsync(Guid id);
    Task<(List<PurchaseOrder> Items, int TotalCount)> GetAllAsync(
        PurchaseStatus? status = null,
        Guid? supplierId = null,
        DateTime? from = null,
        DateTime? to = null,
        int page = 1,
        int pageSize = 20);
    Task<PurchaseOrder?> UpdateAsync(Guid id, UpdatePurchaseOrderRequest request);
    Task<PurchaseOrder> OrderAsync(Guid id);
    Task<PurchaseOrder> ReceiveAsync(Guid purchaseOrderId, ReceivePurchaseRequest request, Guid performedByUserId, string? supplierDeliveryReference = null, string? notes = null);
    Task<bool> CancelAsync(Guid purchaseOrderId);
    Task<List<PurchaseReceiving>> GetReceivingsAsync(Guid purchaseOrderId);
}