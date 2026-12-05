using Microsoft.EntityFrameworkCore;
using SCMS.Api.Data;
using SCMS.Api.DTOs;
using SCMS.Api.Models;

namespace SCMS.Api.Services;

public class LoyaltyService : ILoyaltyService
{
    private readonly AppDbContext _db;
    private readonly IAuditService _audit;

    public LoyaltyService(AppDbContext db, IAuditService audit)
    {
        _db = db;
        _audit = audit;
    }

    public async Task<LoyaltySummaryResponse> GetSummaryAsync(Guid customerId)
    {
        var account = await _db.LoyaltyAccounts.AsNoTracking().FirstOrDefaultAsync(a => a.CustomerId == customerId);
        if (account is null)
        {
            return new LoyaltySummaryResponse { CustomerId = customerId, PointsBalance = 0 };
        }

        var txs = await _db.LoyaltyTransactions.AsNoTracking().Where(t => t.LoyaltyAccountId == account.Id).ToListAsync();
        var earned = txs.Where(t => t.Points > 0).Sum(t => t.Points);
        var redeemed = txs.Where(t => t.Points < 0).Sum(t => -t.Points);

        return new LoyaltySummaryResponse
        {
            CustomerId = customerId,
            PointsBalance = account.PointsBalance,
            TotalEarned = earned,
            TotalRedeemed = redeemed
        };
    }

    public async Task<(List<LoyaltyTransactionResponse> Items, int TotalCount)> GetTransactionsAsync(Guid customerId, int page, int pageSize)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 100) pageSize = 100;

        var account = await _db.LoyaltyAccounts.AsNoTracking().FirstOrDefaultAsync(a => a.CustomerId == customerId);
        if (account is null) return (new List<LoyaltyTransactionResponse>(), 0);

        var q = _db.LoyaltyTransactions.AsNoTracking().Where(t => t.LoyaltyAccountId == account.Id);
        var total = await q.CountAsync();
        var items = await q.OrderByDescending(t => t.CreatedAt).Skip((page - 1) * pageSize).Take(pageSize)
            .Select(t => new LoyaltyTransactionResponse
            {
                Id = t.Id,
                LoyaltyAccountId = t.LoyaltyAccountId,
                SaleId = t.SaleId,
                Type = t.Type.ToString(),
                Points = t.Points,
                CreatedAt = t.CreatedAt,
                CreatedByUserId = t.CreatedByUserId
            }).ToListAsync();

        return (items, total);
    }

    public async Task EarnForSaleAsync(Sale sale, Guid performedByUserId)
    {
        if (sale.CustomerId is null) return;

        var already = await _db.LoyaltyTransactions.AnyAsync(t => t.SaleId == sale.Id && t.Type == LoyaltyTransactionType.Earn);
        if (already) return;

        var account = await _db.LoyaltyAccounts.FirstOrDefaultAsync(a => a.CustomerId == sale.CustomerId);
        if (account is null)
        {
            account = new LoyaltyAccount { CustomerId = sale.CustomerId.Value };
            _db.LoyaltyAccounts.Add(account);
            await _db.SaveChangesAsync();
        }

        var eligible = sale.Subtotal - sale.DiscountAmount;
        if (eligible < 0) eligible = 0;
        var points = (int)Math.Floor(eligible / 10m);
        if (points <= 0) return;

        var tx = new LoyaltyTransaction
        {
            LoyaltyAccountId = account.Id,
            SaleId = sale.Id,
            Type = LoyaltyTransactionType.Earn,
            Points = points,
            CreatedByUserId = performedByUserId
        };
        _db.LoyaltyTransactions.Add(tx);
        account.PointsBalance += points;
        account.UpdatedAt = DateTime.UtcNow;
        _db.LoyaltyAccounts.Update(account);

        await _db.SaveChangesAsync();

        await _audit.LogAsync(performedByUserId, null, "LoyaltyEarn", "LoyaltyAccount", account.Id.ToString(), true,
            new { sale.Id, points });
    }

    public async Task ReverseForSaleAsync(Sale sale, Guid performedByUserId)
    {
        if (sale.CustomerId is null) return;

        var earnTx = await _db.LoyaltyTransactions.FirstOrDefaultAsync(t => t.SaleId == sale.Id && t.Type == LoyaltyTransactionType.Earn);
        if (earnTx is null) return;

        var alreadyReversed = await _db.LoyaltyTransactions.AnyAsync(t => t.SaleId == sale.Id && t.Type == LoyaltyTransactionType.Reversal);
        if (alreadyReversed) return;

        var account = await _db.LoyaltyAccounts.FirstOrDefaultAsync(a => a.CustomerId == sale.CustomerId);
        if (account is null) return;

        var toReverse = Math.Min(earnTx.Points, account.PointsBalance);
        if (toReverse <= 0) return;

        var tx = new LoyaltyTransaction
        {
            LoyaltyAccountId = account.Id,
            SaleId = sale.Id,
            Type = LoyaltyTransactionType.Reversal,
            Points = -toReverse,
            CreatedByUserId = performedByUserId
        };
        _db.LoyaltyTransactions.Add(tx);
        account.PointsBalance -= toReverse;
        account.UpdatedAt = DateTime.UtcNow;
        _db.LoyaltyAccounts.Update(account);

        await _db.SaveChangesAsync();

        await _audit.LogAsync(performedByUserId, null, "LoyaltyReverse", "LoyaltyAccount", account.Id.ToString(), true,
            new { sale.Id, toReverse });
    }
}