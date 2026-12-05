using SCMS.Api.DTOs;
using SCMS.Api.Models;

namespace SCMS.Api.Services;

public interface ISaleService
{
    Task<Sale> CreateAsync(CreateSaleRequest request, Guid soldByUserId);
    Task<Sale?> GetByIdAsync(Guid id);
    Task<(List<Sale> Items, int TotalCount)> GetAllAsync(
        SaleStatus? status = null,
        Guid? customerId = null,
        string? saleNumber = null,
        DateTime? from = null,
        DateTime? to = null,
        int page = 1,
        int pageSize = 20);
    Task<Sale?> UpdateAsync(Guid id, UpdateSaleRequest request);
    Task<SaleItem> AddItemAsync(Guid saleId, AddSaleItemRequest request);
    Task<bool> RemoveItemAsync(Guid saleId, Guid itemId);
    Task<Payment> AddPaymentAsync(Guid saleId, CreatePaymentRequest request, Guid receivedByUserId);
    Task<Sale> CompleteAsync(Guid saleId, Guid performedByUserId);
    Task<Sale> CancelAsync(Guid saleId, CancelSaleRequest request, Guid performedByUserId);
}