using Microsoft.EntityFrameworkCore;
using SCMS.Api.Data;
using SCMS.Api.DTOs;
using SCMS.Api.Models;

namespace SCMS.Api.Services;

public class ReportService : IReportService
{
    private readonly AppDbContext _db;

    public ReportService(AppDbContext db)
    {
        _db = db;
    }

    private static readonly TimeZoneInfo EthiopiaTimeZone = GetEthiopiaTimeZone();

    private static TimeZoneInfo GetEthiopiaTimeZone()
    {
        try { return TimeZoneInfo.FindSystemTimeZoneById("Africa/Addis_Ababa"); }
        catch { return TimeZoneInfo.FindSystemTimeZoneById("E. Africa Standard Time"); }
    }

    private static (DateTime From, DateTime To) Normalize(DateTime from, DateTime to)
    {
        var tz = EthiopiaTimeZone;
        var fUnspec = new DateTime(from.Year, from.Month, from.Day, 0, 0, 0, DateTimeKind.Unspecified);
        var tUnspec = new DateTime(to.Year, to.Month, to.Day, 0, 0, 0, DateTimeKind.Unspecified).AddDays(1);
        var f = TimeZoneInfo.ConvertTimeToUtc(fUnspec, tz);
        var t = TimeZoneInfo.ConvertTimeToUtc(tUnspec, tz);
        if (t <= f) t = f.AddDays(1);
        return (f, t);
    }

    // ---- Dashboard ----

    public async Task<DashboardSummaryResponse> GetDashboardSummaryAsync(DateTime? from = null, DateTime? to = null)
    {
        var today = DateTime.UtcNow.Date;
        var todayEnd = today.AddDays(1);

        var todayRevenue = await _db.Sales.AsNoTracking()
            .Where(s => s.Status == SaleStatus.Completed && s.CompletedAt >= today && s.CompletedAt < todayEnd)
            .SumAsync(s => (decimal?)s.TotalAmount) ?? 0m;

        var todayCount = await _db.Sales.AsNoTracking()
            .CountAsync(s => s.Status == SaleStatus.Completed && s.CompletedAt >= today && s.CompletedAt < todayEnd);

        var totalProducts = await _db.Products.AsNoTracking().CountAsync();
        var totalCustomers = await _db.Customers.AsNoTracking().CountAsync();
        var totalSuppliers = await _db.Suppliers.AsNoTracking().CountAsync();
        var lowStock = await _db.Products.AsNoTracking().CountAsync(p => p.LowStockThreshold.HasValue && p.CurrentStock <= p.LowStockThreshold.Value);
        var outOfStock = await _db.Products.AsNoTracking().CountAsync(p => p.CurrentStock <= 0);
        var inventoryValue = await _db.Products.AsNoTracking()
            .SumAsync(p => (decimal?)(p.CurrentStock * p.CostPrice)) ?? 0m;

        var recentSales = await GetRecentSalesAsync(5);
        var recentPurchases = await GetRecentPurchasesAsync(5);
        var salesTrend = await GetSalesTrendAsync(7);
        var purchaseTrend = await GetPurchaseTrendAsync(7);
        var paymentSummary = await GetPaymentMethodSummaryAsync(today, todayEnd);

        return new DashboardSummaryResponse
        {
            From = from ?? today,
            To = to ?? today,
            TodaySalesRevenue = todayRevenue,
            TodayCompletedSalesCount = todayCount,
            TotalProducts = totalProducts,
            TotalCustomers = totalCustomers,
            TotalSuppliers = totalSuppliers,
            LowStockCount = lowStock,
            OutOfStockCount = outOfStock,
            CurrentInventoryValue = inventoryValue,
            RecentSales = recentSales,
            RecentPurchases = recentPurchases,
            SalesTrend = salesTrend,
            PurchaseTrend = purchaseTrend,
            PaymentMethodSummary = paymentSummary
        };
    }

    public async Task<List<SalesTrendPoint>> GetSalesTrendAsync(int days = 7)
    {
        var end = DateTime.UtcNow.Date.AddDays(1);
        var start = end.AddDays(-days);
        var sales = await _db.Sales.AsNoTracking()
            .Where(s => s.Status == SaleStatus.Completed && s.CompletedAt >= start && s.CompletedAt < end)
            .Select(s => new { s.CompletedAt, s.TotalAmount })
            .ToListAsync();

        var result = new List<SalesTrendPoint>();
        for (int i = days - 1; i >= 0; i--)
        {
            var d = DateTime.UtcNow.Date.AddDays(-i);
            var daySales = sales.Where(s => s.CompletedAt!.Value.Date == d).ToList();
            result.Add(new SalesTrendPoint
            {
                Date = d,
                Label = d.ToString("yyyy-MM-dd"),
                Revenue = daySales.Sum(s => s.TotalAmount),
                TransactionCount = daySales.Count
            });
        }
        return result;
    }

    private async Task<List<PurchaseTrendPoint>> GetPurchaseTrendAsync(int days)
    {
        var end = DateTime.UtcNow.Date.AddDays(1);
        var start = end.AddDays(-days);
        var purchases = await _db.PurchaseOrders.AsNoTracking()
            .Where(p => p.CreatedAt >= start && p.CreatedAt < end)
            .Select(p => new { p.CreatedAt, p.TotalAmount })
            .ToListAsync();

        var result = new List<PurchaseTrendPoint>();
        for (int i = days - 1; i >= 0; i--)
        {
            var d = DateTime.UtcNow.Date.AddDays(-i);
            var dayP = purchases.Where(p => p.CreatedAt.Date == d).ToList();
            result.Add(new PurchaseTrendPoint
            {
                Date = d,
                Label = d.ToString("yyyy-MM-dd"),
                TotalAmount = dayP.Sum(p => p.TotalAmount),
                Count = dayP.Count
            });
        }
        return result;
    }

    public async Task<List<RecentSaleResponse>> GetRecentSalesAsync(int limit = 5)
    {
        return await _db.Sales.AsNoTracking()
            .Where(s => s.Status == SaleStatus.Completed)
            .OrderByDescending(s => s.CompletedAt)
            .Take(limit)
            .Select(s => new RecentSaleResponse
            {
                Id = s.Id,
                SaleNumber = s.SaleNumber,
                CompletedAt = s.CompletedAt,
                TotalAmount = s.TotalAmount,
                SoldByName = s.SoldByUser != null ? s.SoldByUser.FullName : null
            })
            .ToListAsync();
    }

    public async Task<List<RecentPurchaseResponse>> GetRecentPurchasesAsync(int limit = 5)
    {
        return await _db.PurchaseOrders.AsNoTracking()
            .Include(p => p.Supplier)
            .OrderByDescending(p => p.CreatedAt)
            .Take(limit)
            .Select(p => new RecentPurchaseResponse
            {
                Id = p.Id,
                PurchaseNumber = p.PurchaseNumber,
                Status = p.Status,
                TotalAmount = p.TotalAmount,
                SupplierName = p.Supplier != null ? p.Supplier.Name : null,
                CreatedAt = p.CreatedAt
            })
            .ToListAsync();
    }

    private async Task<List<PaymentMethodSummary>> GetPaymentMethodSummaryAsync(DateTime from, DateTime to)
    {
        var end = to;
        var payments = await _db.Payments.AsNoTracking()
            .Where(p => p.PaidAt >= from && p.PaidAt < end)
            .GroupBy(p => p.PaymentMethod)
            .Select(g => new PaymentMethodSummary
            {
                PaymentMethod = g.Key,
                TotalAmount = g.Sum(p => p.Amount),
                Count = g.Count()
            })
            .ToListAsync();
        return payments;
    }

    // ---- Sales reports ----

    public async Task<List<SalesReportRow>> GetSalesReportAsync(DateTime from, DateTime to, string groupBy = "day")
    {
        var (f, t) = Normalize(from, to);
        var sales = await _db.Sales.AsNoTracking()
            .Where(s => s.CreatedAt >= f && s.CreatedAt < t)
            .Select(s => new { s.Status, s.TotalAmount, s.CompletedAt, s.CreatedAt })
            .ToListAsync();

        var completed = sales.Where(s => s.Status == SaleStatus.Completed).ToList();
        var cancelled = sales.Where(s => s.Status == SaleStatus.Cancelled).ToList();

        var groups = new Dictionary<string, (DateTime Start, decimal Rev, int Cnt, decimal CancelRev, int CancelCnt)>();

        Func<DateTime, (string Key, DateTime Start)> keyFn = groupBy.ToLower() switch
        {
            "week" => d => ($"{d.Year}-W{System.Globalization.ISOWeek.GetWeekOfYear(d)}", d.Date.AddDays(-(int)d.DayOfWeek)),
            "month" => d => ($"{d.Year}-{d.Month:D2}", new DateTime(d.Year, d.Month, 1)),
            _ => d => (d.ToString("yyyy-MM-dd"), d.Date)
        };

        foreach (var s in completed)
        {
            var date = (s.CompletedAt ?? s.CreatedAt).Date;
            var (key, start) = keyFn(date);
            if (!groups.ContainsKey(key)) groups[key] = (start, 0, 0, 0, 0);
            var g = groups[key];
            groups[key] = (g.Start, g.Rev + s.TotalAmount, g.Cnt + 1, g.CancelRev, g.CancelCnt);
        }
        foreach (var s in cancelled)
        {
            var date = s.CreatedAt.Date;
            var (key, start) = keyFn(date);
            if (!groups.ContainsKey(key)) groups[key] = (start, 0, 0, 0, 0);
            var g = groups[key];
            groups[key] = (g.Start, g.Rev, g.Cnt, g.CancelRev + s.TotalAmount, g.CancelCnt + 1);
        }

        return groups.OrderBy(kv => kv.Value.Start)
            .Select(kv => new SalesReportRow
            {
                Period = kv.Key,
                PeriodStart = kv.Value.Start,
                Revenue = kv.Value.Rev,
                TransactionCount = kv.Value.Cnt,
                AverageSaleValue = kv.Value.Cnt > 0 ? kv.Value.Rev / kv.Value.Cnt : 0,
                CancelledRevenue = kv.Value.CancelRev,
                CancelledCount = kv.Value.CancelCnt
            }).ToList();
    }

    public async Task<List<TopProductResponse>> GetTopProductsAsync(DateTime from, DateTime to, int limit = 10)
    {
        var (f, t) = Normalize(from, to);
        var items = await (from si in _db.SaleItems.AsNoTracking()
                           join s in _db.Sales.AsNoTracking() on si.SaleId equals s.Id
                           where s.Status == SaleStatus.Completed && s.CompletedAt >= f && s.CompletedAt < t
                           group si by new { si.ProductId, si.ProductNameSnapshot, si.Sku } into g
                           select new
                           {
                               g.Key.ProductId,
                               g.Key.ProductNameSnapshot,
                               g.Key.Sku,
                               Qty = g.Sum(x => x.Quantity),
                               Rev = g.Sum(x => x.LineTotal)
                           })
            .OrderByDescending(x => x.Qty)
            .Take(limit)
            .ToListAsync();

        return items.Select(x => new TopProductResponse
        {
            ProductId = x.ProductId,
            Name = x.ProductNameSnapshot,
            Sku = x.Sku,
            QuantitySold = x.Qty,
            Revenue = x.Rev
        }).ToList();
    }

    public async Task<List<TopCustomerResponse>> GetTopCustomersAsync(DateTime from, DateTime to, int limit = 10)
    {
        var (f, t) = Normalize(from, to);
        var items = await (from s in _db.Sales.AsNoTracking()
                           where s.Status == SaleStatus.Completed && s.CustomerId != null && s.CompletedAt >= f && s.CompletedAt < t
                           group s by new { s.CustomerId, s.Customer!.Name } into g
                           select new
                           {
                               CustomerId = g.Key.CustomerId!.Value,
                               CustomerName = g.Key.Name,
                               TotalRevenue = g.Sum(x => x.TotalAmount),
                               SalesCount = g.Count(),
                               LastSaleDate = g.Max(x => x.CompletedAt)
                           })
            .OrderByDescending(x => x.TotalRevenue)
            .Take(limit)
            .ToListAsync();

        return items.Select(x => new TopCustomerResponse
        {
            CustomerId = x.CustomerId,
            CustomerName = x.CustomerName,
            TotalRevenue = x.TotalRevenue,
            SalesCount = x.SalesCount,
            LastSaleDate = x.LastSaleDate
        }).ToList();
    }

    public async Task<List<TopCustomerResponse>> GetRepeatCustomersAsync(DateTime from, DateTime to, int limit = 100)
    {
        var (f, t) = Normalize(from, to);
        var items = await (from s in _db.Sales.AsNoTracking()
                           where s.Status == SaleStatus.Completed && s.CustomerId != null && s.CompletedAt >= f && s.CompletedAt < t
                           group s by new { s.CustomerId, s.Customer!.Name } into g
                           where g.Count() >= 2
                           select new
                           {
                               CustomerId = g.Key.CustomerId!.Value,
                               CustomerName = g.Key.Name,
                               TotalRevenue = g.Sum(x => x.TotalAmount),
                               SalesCount = g.Count(),
                               LastSaleDate = g.Max(x => x.CompletedAt)
                           })
            .OrderByDescending(x => x.TotalRevenue)
            .Take(limit)
            .ToListAsync();

        return items.Select(x => new TopCustomerResponse
        {
            CustomerId = x.CustomerId,
            CustomerName = x.CustomerName,
            TotalRevenue = x.TotalRevenue,
            SalesCount = x.SalesCount,
            LastSaleDate = x.LastSaleDate
        }).ToList();
    }

    public async Task<List<SalesByCategoryResponse>> GetSalesByCategoryAsync(DateTime from, DateTime to)
    {
        var (f, t) = Normalize(from, to);
        var rows = await (from si in _db.SaleItems.AsNoTracking()
                          join s in _db.Sales.AsNoTracking() on si.SaleId equals s.Id
                          join p in _db.Products.AsNoTracking() on si.ProductId equals p.Id
                          join c in _db.Categories.AsNoTracking() on p.CategoryId equals c.Id
                          where s.Status == SaleStatus.Completed && s.CompletedAt >= f && s.CompletedAt < t
                          group si by new { c.Id, c.Name } into g
                          select new
                          {
                              CategoryId = (Guid?)g.Key.Id,
                              CategoryName = g.Key.Name,
                              Revenue = g.Sum(x => x.LineTotal),
                              Qty = g.Sum(x => x.Quantity),
                              Cnt = g.Select(x => x.SaleId).Distinct().Count()
                          })
            .ToListAsync();

        return rows.Select(r => new SalesByCategoryResponse
        {
            CategoryId = r.CategoryId,
            CategoryName = r.CategoryName,
            Revenue = r.Revenue,
            TransactionCount = r.Cnt,
            QuantitySold = r.Qty
        }).ToList();
    }

    public async Task<List<SalesByCashierResponse>> GetSalesByCashierAsync(DateTime from, DateTime to)
    {
        var (f, t) = Normalize(from, to);
        var rows = await _db.Sales.AsNoTracking()
            .Where(s => s.Status == SaleStatus.Completed && s.CompletedAt >= f && s.CompletedAt < t)
            .GroupBy(s => new { s.SoldByUserId, s.SoldByUser!.FullName })
            .Select(g => new
            {
                UserId = g.Key.SoldByUserId,
                UserName = g.Key.FullName,
                Revenue = g.Sum(s => s.TotalAmount),
                Count = g.Count()
            })
            .ToListAsync();

        return rows.Select(r => new SalesByCashierResponse
        {
            UserId = r.UserId,
            UserName = r.UserName,
            Revenue = r.Revenue,
            TransactionCount = r.Count,
            AverageSaleValue = r.Count > 0 ? r.Revenue / r.Count : 0
        }).ToList();
    }

    public async Task<List<SalesByPaymentMethodResponse>> GetSalesByPaymentMethodAsync(DateTime from, DateTime to)
    {
        var (f, t) = Normalize(from, to);
        // join payments to completed sales in range
        var rows = await (from p in _db.Payments.AsNoTracking()
                          join s in _db.Sales.AsNoTracking() on p.SaleId equals s.Id
                          where s.Status == SaleStatus.Completed && s.CompletedAt >= f && s.CompletedAt < t
                          group p by p.PaymentMethod into g
                          select new
                          {
                              Method = g.Key,
                              Total = g.Sum(x => x.Amount),
                              Cnt = g.Count()
                          })
            .ToListAsync();

        return rows.Select(r => new SalesByPaymentMethodResponse
        {
            PaymentMethod = r.Method,
            TotalAmount = r.Total,
            Count = r.Cnt
        }).ToList();
    }

    // ---- Inventory reports ----

    public async Task<(List<StockLevelResponse> Items, int TotalCount)> GetStockLevelsAsync(Guid? categoryId = null, bool? lowStockOnly = null, bool? isActive = null, int page = 1, int pageSize = 20)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 100) pageSize = 100;

        var query = _db.Products.AsNoTracking().Include(p => p.Category).AsQueryable();
        if (categoryId.HasValue) query = query.Where(p => p.CategoryId == categoryId.Value);
        if (isActive.HasValue) query = query.Where(p => p.IsActive == isActive.Value);
        if (lowStockOnly == true) query = query.Where(p => p.LowStockThreshold.HasValue && p.CurrentStock <= p.LowStockThreshold.Value);

        var total = await query.CountAsync();
        var items = await query.OrderBy(p => p.Name).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        return (items.Select(p => new StockLevelResponse
        {
            ProductId = p.Id,
            Sku = p.Sku,
            Name = p.Name,
            CategoryName = p.Category?.Name,
            Unit = p.Unit,
            CurrentStock = p.CurrentStock,
            LowStockThreshold = p.LowStockThreshold,
            IsLowStock = p.LowStockThreshold.HasValue && p.CurrentStock <= p.LowStockThreshold.Value,
            IsActive = p.IsActive,
            CostPrice = p.CostPrice,
            EstimatedValue = p.CurrentStock * p.CostPrice
        }).ToList(), total);
    }

    public async Task<List<StockLevelResponse>> GetLowStockAsync()
    {
        var (items, _) = await GetStockLevelsAsync(lowStockOnly: true, isActive: true, page: 1, pageSize: 1000);
        return items;
    }

    public async Task<List<StockLevelResponse>> GetOutOfStockAsync()
    {
        var products = await _db.Products.AsNoTracking().Include(p => p.Category)
            .Where(p => p.CurrentStock <= 0).OrderBy(p => p.Name).ToListAsync();
        return products.Select(p => new StockLevelResponse
        {
            ProductId = p.Id,
            Sku = p.Sku,
            Name = p.Name,
            CategoryName = p.Category?.Name,
            Unit = p.Unit,
            CurrentStock = p.CurrentStock,
            LowStockThreshold = p.LowStockThreshold,
            IsLowStock = p.LowStockThreshold.HasValue && p.CurrentStock <= p.LowStockThreshold.Value,
            IsActive = p.IsActive,
            CostPrice = p.CostPrice,
            EstimatedValue = p.CurrentStock * p.CostPrice
        }).ToList();
    }

    public async Task<(List<MovementReportRow> Items, int TotalCount)> GetMovementReportAsync(Guid? productId = null, StockMovementType? movementType = null, DateTime? from = null, DateTime? to = null, int page = 1, int pageSize = 20)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 100) pageSize = 100;

        var query = _db.StockMovements.AsNoTracking().Include(m => m.Product).AsQueryable();
        if (productId.HasValue) query = query.Where(m => m.ProductId == productId.Value);
        if (movementType.HasValue) query = query.Where(m => m.MovementType == movementType.Value);
        if (from.HasValue) query = query.Where(m => m.CreatedAt >= DateTime.SpecifyKind(from.Value.Date, DateTimeKind.Utc));
        if (to.HasValue) query = query.Where(m => m.CreatedAt < DateTime.SpecifyKind(to.Value.Date.AddDays(1), DateTimeKind.Utc));

        var total = await query.CountAsync();
        var items = await query.OrderByDescending(m => m.CreatedAt).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        return (items.Select(m => new MovementReportRow
        {
            Id = m.Id,
            ProductId = m.ProductId,
            Sku = m.Product?.Sku ?? string.Empty,
            ProductName = m.Product?.Name ?? string.Empty,
            MovementType = m.MovementType,
            QuantityChange = m.QuantityChange,
            ReferenceType = m.ReferenceType,
            ReferenceId = m.ReferenceId,
            Reason = m.Reason,
            CreatedAt = m.CreatedAt
        }).ToList(), total);
    }

    public async Task<List<ReconciliationReportRow>> GetReconciliationAsync()
    {
        var products = await _db.Products.AsNoTracking().OrderBy(p => p.Name).ToListAsync();
        var result = new List<ReconciliationReportRow>();
        foreach (var p in products)
        {
            var ledgerSum = await _db.StockMovements.AsNoTracking()
                .Where(m => m.ProductId == p.Id)
                .SumAsync(m => (decimal?)m.QuantityChange) ?? 0m;
            var diff = ledgerSum - p.CurrentStock;
            result.Add(new ReconciliationReportRow
            {
                ProductId = p.Id,
                Sku = p.Sku,
                Name = p.Name,
                LedgerBalance = ledgerSum,
                CachedBalance = p.CurrentStock,
                Difference = diff,
                Status = diff == 0 ? "OK" : "MISMATCH"
            });
        }
        return result;
    }

    // ---- Purchase reports ----

    public async Task<PurchaseSummaryResponse> GetPurchaseSummaryAsync(DateTime from, DateTime to)
    {
        var (f, t) = Normalize(from, to);
        var purchases = await _db.PurchaseOrders.AsNoTracking()
            .Where(p => p.CreatedAt >= f && p.CreatedAt < t)
            .ToListAsync();

        var outstandingQty = await _db.PurchaseOrderItems.AsNoTracking()
            .Where(i => purchases.Select(p => p.Id).Contains(i.PurchaseOrderId))
            .SumAsync(i => (decimal?)(i.OrderedQuantity - i.ReceivedQuantity)) ?? 0m;

        return new PurchaseSummaryResponse
        {
            TotalPurchases = purchases.Count,
            DraftCount = purchases.Count(p => p.Status == PurchaseStatus.Draft),
            OrderedCount = purchases.Count(p => p.Status == PurchaseStatus.Ordered),
            PartiallyReceivedCount = purchases.Count(p => p.Status == PurchaseStatus.PartiallyReceived),
            ReceivedCount = purchases.Count(p => p.Status == PurchaseStatus.Received),
            CancelledCount = purchases.Count(p => p.Status == PurchaseStatus.Cancelled),
            TotalSpending = purchases.Where(p => p.Status != PurchaseStatus.Cancelled).Sum(p => p.TotalAmount),
            ReceivedSpending = purchases.Where(p => p.Status == PurchaseStatus.Received).Sum(p => p.TotalAmount),
            OutstandingQuantity = outstandingQty
        };
    }

    public async Task<(List<PurchaseReportRow> Items, int TotalCount)> GetPurchaseReportAsync(DateTime from, DateTime to, Guid? supplierId = null, PurchaseStatus? status = null, int page = 1, int pageSize = 20)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 100) pageSize = 100;
        var (f, t) = Normalize(from, to);

        var query = _db.PurchaseOrders.AsNoTracking().Include(p => p.Supplier)
            .Where(p => p.CreatedAt >= f && p.CreatedAt < t).AsQueryable();
        if (supplierId.HasValue) query = query.Where(p => p.SupplierId == supplierId.Value);
        if (status.HasValue) query = query.Where(p => p.Status == status.Value);

        var total = await query.CountAsync();
        var items = await query.OrderByDescending(p => p.CreatedAt).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        return (items.Select(p => new PurchaseReportRow
        {
            Id = p.Id,
            PurchaseNumber = p.PurchaseNumber,
            SupplierName = p.Supplier?.Name,
            Status = p.Status,
            TotalAmount = p.TotalAmount,
            PurchaseDate = p.PurchaseDate,
            CreatedAt = p.CreatedAt
        }).ToList(), total);
    }

    public async Task<List<PurchaseBySupplierResponse>> GetPurchasesBySupplierAsync(DateTime from, DateTime to)
    {
        var (f, t) = Normalize(from, to);
        var rows = await _db.PurchaseOrders.AsNoTracking()
            .Include(p => p.Supplier)
            .Where(p => p.CreatedAt >= f && p.CreatedAt < t && p.Status != PurchaseStatus.Cancelled)
            .GroupBy(p => new { p.SupplierId, p.Supplier!.Name })
            .Select(g => new
            {
                SupplierId = g.Key.SupplierId,
                SupplierName = g.Key.Name,
                Count = g.Count(),
                Total = g.Sum(p => p.TotalAmount),
                Received = g.Where(p => p.Status == PurchaseStatus.Received).Sum(p => p.TotalAmount)
            })
            .ToListAsync();

        return rows.Select(r => new PurchaseBySupplierResponse
        {
            SupplierId = r.SupplierId,
            SupplierName = r.SupplierName,
            PurchaseCount = r.Count,
            TotalAmount = r.Total,
            ReceivedAmount = r.Received
        }).ToList();
    }

    public async Task<(List<ReceivingHistoryResponse> Items, int TotalCount)> GetReceivingHistoryAsync(DateTime from, DateTime to, int page = 1, int pageSize = 20)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 100) pageSize = 100;
        var (f, t) = Normalize(from, to);

        var query = _db.PurchaseReceivings.AsNoTracking()
            .Include(r => r.Purchase)
            .Where(r => r.ReceivedAt >= f && r.ReceivedAt < t);
        var total = await query.CountAsync();
        var items = await query.OrderByDescending(r => r.ReceivedAt).Skip((page - 1) * pageSize).Take(pageSize)
            .Include(r => r.Items).ToListAsync();

        return (items.Select(r => new ReceivingHistoryResponse
        {
            Id = r.Id,
            ReceivingNumber = r.ReceivingNumber,
            PurchaseId = r.PurchaseId,
            PurchaseNumber = r.Purchase?.PurchaseNumber,
            ReceivedAt = r.ReceivedAt,
            ReceivedByUserId = r.ReceivedByUserId,
            ItemCount = r.Items.Count,
            TotalQuantity = r.Items.Sum(i => i.QuantityReceived)
        }).ToList(), total);
    }

    // ---- Financial ----

    public async Task<PaymentSummaryResponse> GetPaymentSummaryAsync(DateTime from, DateTime to)
    {
        var (f, t) = Normalize(from, to);

        var salesRevenue = await _db.Sales.AsNoTracking()
            .Where(s => s.Status == SaleStatus.Completed && s.CompletedAt >= f && s.CompletedAt < t)
            .SumAsync(s => (decimal?)s.TotalAmount) ?? 0m;

        var purchaseSpending = await _db.PurchaseOrders.AsNoTracking()
            .Where(p => p.Status != PurchaseStatus.Cancelled && p.CreatedAt >= f && p.CreatedAt < t)
            .SumAsync(p => (decimal?)p.TotalAmount) ?? 0m;

        // payments joined to completed sales in range
        var payments = await (from p in _db.Payments.AsNoTracking()
                              join s in _db.Sales.AsNoTracking() on p.SaleId equals s.Id
                              where s.Status == SaleStatus.Completed && s.CompletedAt >= f && s.CompletedAt < t
                              select p).ToListAsync();

        var byMethod = payments
            .GroupBy(p => p.PaymentMethod)
            .Select(g => new SalesByPaymentMethodResponse
            {
                PaymentMethod = g.Key,
                TotalAmount = g.Sum(p => p.Amount),
                Count = g.Count()
            }).ToList();

        var cashCollected = payments.Where(p => p.PaymentMethod == PaymentMethod.Cash).Sum(p => p.Amount);
        var bankCollected = payments.Where(p => p.PaymentMethod == PaymentMethod.BankTransfer).Sum(p => p.Amount);
        var telebirr = payments.Where(p => p.PaymentMethod == PaymentMethod.Telebirr).Sum(p => p.Amount);
        var chapa = payments.Where(p => p.PaymentMethod == PaymentMethod.Chapa).Sum(p => p.Amount);
        var totalCollected = payments.Sum(p => p.Amount);

        // gross profit estimate from sale items cost snapshots
        var saleItems = await (from si in _db.SaleItems.AsNoTracking()
                               join s in _db.Sales.AsNoTracking() on si.SaleId equals s.Id
                               where s.Status == SaleStatus.Completed && s.CompletedAt >= f && s.CompletedAt < t
                               select si).ToListAsync();
        var cogs = saleItems.Sum(si => (si.UnitCostSnapshot ?? 0m) * si.Quantity);
        var grossProfit = salesRevenue - cogs;

        return new PaymentSummaryResponse
        {
            From = f,
            To = t.AddDays(-1),
            TotalCollected = totalCollected,
            CashCollected = cashCollected,
            BankTransferCollected = bankCollected,
            TelebirrRecorded = telebirr,
            ChapaRecorded = chapa,
            ByMethod = byMethod,
            SalesRevenue = salesRevenue,
            PurchaseSpending = purchaseSpending,
            EstimatedGrossProfit = grossProfit
        };
    }

    public async Task<ProfitabilityReportResponse> GetProfitabilityAsync(DateTime from, DateTime to)
    {
        var (f, t) = Normalize(from, to);

        var saleItems = await (from si in _db.SaleItems.AsNoTracking()
                               join s in _db.Sales.AsNoTracking() on si.SaleId equals s.Id
                               where s.Status == SaleStatus.Completed && s.CompletedAt >= f && s.CompletedAt < t
                               select si).ToListAsync();

        var salesRevenue = await _db.Sales.AsNoTracking()
            .Where(s => s.Status == SaleStatus.Completed && s.CompletedAt >= f && s.CompletedAt < t)
            .SumAsync(s => (decimal?)s.TotalAmount) ?? 0m;

        var cogs = saleItems.Sum(si => (si.UnitCostSnapshot ?? 0m) * si.Quantity);
        var grossProfit = salesRevenue - cogs;
        var grossMargin = salesRevenue != 0 ? grossProfit / salesRevenue : 0m;

        return new ProfitabilityReportResponse
        {
            From = f,
            To = t.AddDays(-1),
            Revenue = salesRevenue,
            CostOfGoodsSold = cogs,
            GrossProfit = grossProfit,
            GrossMargin = grossMargin
        };
    }
}
