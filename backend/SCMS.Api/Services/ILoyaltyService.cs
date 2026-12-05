using SCMS.Api.DTOs;
using SCMS.Api.Models;

namespace SCMS.Api.Services;

public interface ILoyaltyService
{
    Task<LoyaltySummaryResponse> GetSummaryAsync(Guid customerId);
    Task<(List<LoyaltyTransactionResponse> Items, int TotalCount)> GetTransactionsAsync(Guid customerId, int page, int pageSize);
    Task EarnForSaleAsync(Sale sale, Guid performedByUserId);
    Task ReverseForSaleAsync(Sale sale, Guid performedByUserId);
}