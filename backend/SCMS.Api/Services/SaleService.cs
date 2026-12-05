using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using SCMS.Api.Data;
using SCMS.Api.DTOs;
using SCMS.Api.Models;
using System.Security.Claims;

namespace SCMS.Api.Services;

public class SaleService : ISaleService
{
    private readonly AppDbContext _db;
    private readonly IAuditService _audit;
    private readonly IHttpContextAccessor _http;
    private readonly ILoyaltyService _loyalty;

    public SaleService(AppDbContext db, IAuditService audit, IHttpContextAccessor http, ILoyaltyService loyalty)
    {
        _db = db;
        _audit = audit;
        _http = http;
        _loyalty = loyalty;
    }

    private (Guid? userId, string? username) CurrentUser()
    {
        var u = _http.HttpContext?.User;
        var idStr = u?.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? u?.FindFirst("sub")?.Value;
        Guid? id = Guid.TryParse(idStr, out var g) ? g : null;
        return (id, u?.Identity?.Name);
    }

    private bool IsPostgres => _db.Database.ProviderName?.Contains("Npgsql", StringComparison.OrdinalIgnoreCase) == true;

    private async Task<Product?> LockProductAsync(Guid productId)
    {
        if (IsPostgres)
        {
            var list = await _db.Products
                .FromSqlRaw("SELECT * FROM \"Products\" WHERE \"Id\" = {0} FOR UPDATE", productId)
                .AsNoTracking()
                .ToListAsync();
            return list.FirstOrDefault();
        }
        return await _db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == productId);
    }

    private static string NewSaleNumber() =>
        $"SL-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";

    private async Task<Sale?> LoadAsync(Guid id)
    {
        return await _db.Sales
            .Include(s => s.Customer)
            .Include(s => s.SoldByUser)
            .Include(s => s.CancelledByUser)
            .Include(s => s.Items)
            .Include(s => s.Payments)
            .Include(s => s.Discount)
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    private static void Recompute(Sale sale)
    {
        sale.Subtotal = sale.Items.Sum(i => i.LineTotal);
        sale.TotalAmount = sale.Subtotal - sale.DiscountAmount + sale.TaxAmount;
        if (sale.TotalAmount < 0) sale.TotalAmount = 0;
        sale.UpdatedAt = DateTime.UtcNow;
    }

    public async Task<Sale> CreateAsync(CreateSaleRequest request, Guid soldByUserId)
    {
        if (request.CustomerId.HasValue)
        {
            var customer = await _db.Customers.FindAsync(request.CustomerId.Value);
            if (customer is null) throw new KeyNotFoundException("Customer not found.");
        }

        var sale = new Sale
        {
            SaleNumber = NewSaleNumber(),
            CustomerId = request.CustomerId,
            Notes = request.Notes,
            SoldByUserId = soldByUserId,
            Status = SaleStatus.Draft
        };

        _db.Sales.Add(sale);
        await _db.SaveChangesAsync();

        var seller = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == soldByUserId);
        await _audit.LogAsync(soldByUserId, seller?.Username, "SaleCreated", "Sale", sale.Id.ToString(), true,
            new { sale.SaleNumber, sale.Status });

        return (await LoadAsync(sale.Id))!;
    }

    public async Task<Sale?> GetByIdAsync(Guid id) => await LoadAsync(id);

    public async Task<(List<Sale> Items, int TotalCount)> GetAllAsync(
        SaleStatus? status = null,
        Guid? customerId = null,
        string? saleNumber = null,
        DateTime? from = null,
        DateTime? to = null,
        int page = 1,
        int pageSize = 20)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 100) pageSize = 100;

        var query = _db.Sales
            .Include(s => s.Customer)
            .Include(s => s.Items)
            .Include(s => s.Payments)
            .AsQueryable();

        if (status.HasValue) query = query.Where(s => s.Status == status.Value);
        if (customerId.HasValue) query = query.Where(s => s.CustomerId == customerId.Value);
        if (!string.IsNullOrWhiteSpace(saleNumber)) query = query.Where(s => s.SaleNumber.Contains(saleNumber));
        if (from.HasValue) { var f = from.Value.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(from.Value, DateTimeKind.Utc) : from.Value.ToUniversalTime(); query = query.Where(s => s.CreatedAt >= f); }
        if (to.HasValue) { var t = to.Value.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(to.Value, DateTimeKind.Utc) : to.Value.ToUniversalTime(); query = query.Where(s => s.CreatedAt <= t); }

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(s => s.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, total);
    }

    public async Task<Sale?> UpdateAsync(Guid id, UpdateSaleRequest request)
    {
        var sale = await _db.Sales.FindAsync(id);
        if (sale is null) return null;
        if (sale.Status != SaleStatus.Draft)
            throw new InvalidOperationException("Only draft sales can be updated.");

        if (request.CustomerId.HasValue)
        {
            if (request.CustomerId.Value != Guid.Empty)
            {
                var customer = await _db.Customers.FindAsync(request.CustomerId.Value);
                if (customer is null) throw new KeyNotFoundException("Customer not found.");
            }
            sale.CustomerId = request.CustomerId.Value == Guid.Empty ? null : request.CustomerId;
        }
        if (request.Notes is not null) sale.Notes = request.Notes;
        if (request.DiscountAmount.HasValue)
        {
            if (request.DiscountAmount.Value < 0) throw new ArgumentException("Discount cannot be negative.");
            sale.DiscountAmount = request.DiscountAmount.Value;
        }
        if (request.DiscountId.HasValue)
        {
            sale.DiscountId = request.DiscountId.Value == Guid.Empty ? null : request.DiscountId;
        }

        // recompute total from items
        var items = await _db.SaleItems.Where(i => i.SaleId == id).ToListAsync();
        sale.Subtotal = items.Sum(i => i.LineTotal);
        sale.TotalAmount = sale.Subtotal - sale.DiscountAmount + sale.TaxAmount;
        if (sale.TotalAmount < 0) throw new ArgumentException("Discount cannot exceed subtotal.");
        sale.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();
        return await LoadAsync(id);
    }

    public async Task<SaleItem> AddItemAsync(Guid saleId, AddSaleItemRequest request)
    {
        if (request.Quantity <= 0) throw new ArgumentException("Quantity must be greater than zero.");

        var sale = await _db.Sales.Include(s => s.Items).FirstOrDefaultAsync(s => s.Id == saleId);
        if (sale is null) throw new KeyNotFoundException("Sale not found.");
        if (sale.Status != SaleStatus.Draft) throw new InvalidOperationException("Only draft sales can be modified.");

        var product = await _db.Products.FindAsync(request.ProductId);
        if (product is null) throw new KeyNotFoundException("Product not found.");
        if (!product.IsActive) throw new InvalidOperationException("Product is inactive.");

        var item = new SaleItem
        {
            SaleId = sale.Id,
            ProductId = product.Id,
            ProductNameSnapshot = product.Name,
            Sku = product.Sku,
            Unit = product.Unit,
            Quantity = request.Quantity,
            UnitPrice = product.SellingPrice,
            UnitCostSnapshot = product.CostPrice,
            DiscountAmount = 0m,
            LineTotal = request.Quantity * product.SellingPrice
        };

        _db.SaleItems.Add(item);
        await _db.SaveChangesAsync();

        // recompute sale totals
        var s = await _db.Sales.FindAsync(saleId);
        var items = await _db.SaleItems.Where(i => i.SaleId == saleId).ToListAsync();
        s!.Subtotal = items.Sum(i => i.LineTotal);
        s.TotalAmount = s.Subtotal - s.DiscountAmount + s.TaxAmount;
        s.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        return item;
    }

    public async Task<bool> RemoveItemAsync(Guid saleId, Guid itemId)
    {
        var sale = await _db.Sales.FindAsync(saleId);
        if (sale is null) return false;
        if (sale.Status != SaleStatus.Draft) throw new InvalidOperationException("Only draft sales can be modified.");

        var item = await _db.SaleItems.FirstOrDefaultAsync(i => i.Id == itemId && i.SaleId == saleId);
        if (item is null) return false;

        _db.SaleItems.Remove(item);
        await _db.SaveChangesAsync();

        var s = await _db.Sales.FindAsync(saleId);
        var items = await _db.SaleItems.Where(i => i.SaleId == saleId).ToListAsync();
        s!.Subtotal = items.Sum(i => i.LineTotal);
        s.TotalAmount = s.Subtotal - s.DiscountAmount + s.TaxAmount;
        s.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return true;
    }

    public async Task<Payment> AddPaymentAsync(Guid saleId, CreatePaymentRequest request, Guid receivedByUserId)
    {
        var sale = await _db.Sales.Include(s => s.Payments).FirstOrDefaultAsync(s => s.Id == saleId);
        if (sale is null) throw new KeyNotFoundException("Sale not found.");
        if (sale.Status != SaleStatus.Draft) throw new InvalidOperationException("Payments can only be added to draft sales.");

        if (request.Amount <= 0) throw new ArgumentException("Payment amount must be greater than zero.");

        // idempotency handling
        if (!string.IsNullOrWhiteSpace(request.IdempotencyKey))
        {
            var existing = await _db.Payments.FirstOrDefaultAsync(p => p.SaleId == saleId && p.IdempotencyKey == request.IdempotencyKey);
            if (existing is not null)
            {
                // validate same payload
                if (existing.PaymentMethod != request.PaymentMethod || existing.Amount != request.Amount || existing.ReferenceNumber != request.ReferenceNumber)
                    throw new InvalidOperationException("Idempotency key already used with different payment details.");
                return existing;
            }
        }

        // overpayment handling: non-cash cannot exceed outstanding
        var outstanding = sale.TotalAmount - sale.PaidAmount;
        if (request.PaymentMethod != PaymentMethod.Cash)
        {
            if (request.Amount > outstanding + 0.0001m)
                throw new InvalidOperationException("Non-cash payment exceeds outstanding amount.");
        }

        var payment = new Payment
        {
            SaleId = sale.Id,
            PaymentMethod = request.PaymentMethod,
            Amount = request.Amount,
            ReferenceNumber = request.ReferenceNumber,
            IdempotencyKey = string.IsNullOrWhiteSpace(request.IdempotencyKey) ? null : request.IdempotencyKey,
            PaymentStatus = PaymentStatus.Completed,
            ReceivedByUserId = receivedByUserId
        };

        _db.Payments.Add(payment);
        sale.PaidAmount += request.Amount;
        sale.UpdatedAt = DateTime.UtcNow;
        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // concurrent duplicate
            var existing = await _db.Payments.AsNoTracking().FirstOrDefaultAsync(p => p.SaleId == saleId && p.IdempotencyKey == request.IdempotencyKey);
            if (existing is not null) return existing;
            throw;
        }

        var receiver = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == receivedByUserId);
        await _audit.LogAsync(receivedByUserId, receiver?.Username, "PaymentRecorded", "Payment", payment.Id.ToString(), true,
            new { sale.Id, request.PaymentMethod, request.Amount, request.ReferenceNumber });

        return payment;
    }

    public async Task<Sale> CompleteAsync(Guid saleId, Guid performedByUserId)
    {
        var sale = await LoadAsync(saleId);
        if (sale is null) throw new KeyNotFoundException("Sale not found.");
        if (sale.Status == SaleStatus.Completed) return sale; // idempotent
        if (sale.Status == SaleStatus.Cancelled) throw new InvalidOperationException("Cannot complete a cancelled sale.");
        if (sale.Status != SaleStatus.Draft) throw new InvalidOperationException("Sale is not in draft status.");

        // recompute totals authoritatively
        var items = await _db.SaleItems.Where(i => i.SaleId == saleId).ToListAsync();
        sale.Subtotal = items.Sum(i => i.LineTotal);

        // apply discount from Discount entity if linked
        if (sale.DiscountId.HasValue)
        {
            var discount = await _db.Discounts.FirstOrDefaultAsync(d => d.Id == sale.DiscountId.Value);
            if (discount is null || !discount.IsActive || DateTime.UtcNow < discount.StartDate || DateTime.UtcNow >= discount.EndDate)
                throw new InvalidOperationException("Discount is not valid.");

            decimal amount = 0;
            if (discount.Type == DiscountType.Percentage)
                amount = sale.Subtotal * (discount.Value / 100m);
            else
                amount = discount.Value;

            if (discount.MaxDiscount.HasValue && amount > discount.MaxDiscount.Value)
                amount = discount.MaxDiscount.Value;
            if (amount > sale.Subtotal) amount = sale.Subtotal;
            sale.DiscountAmount = amount;
        }

        sale.TotalAmount = sale.Subtotal - sale.DiscountAmount + sale.TaxAmount;
        if (sale.TotalAmount < 0) throw new ArgumentException("Discount cannot exceed subtotal.");

        var payments = await _db.Payments.Where(p => p.SaleId == saleId).ToListAsync();
        var paid = payments.Where(p => p.PaymentStatus == PaymentStatus.Completed).Sum(p => p.Amount);
        sale.PaidAmount = paid;

        if (paid < sale.TotalAmount)
            throw new InvalidOperationException("Insufficient payment.");

        // overpayment / change handling
        var change = paid - sale.TotalAmount;
        if (change > 0)
        {
            // require enough cash payments to make change
            var cashPaid = payments.Where(p => p.PaymentMethod == PaymentMethod.Cash && p.PaymentStatus == PaymentStatus.Completed).Sum(p => p.Amount);
            if (cashPaid < change)
                throw new InvalidOperationException("Overpayment cannot be refunded: insufficient cash.");
        }
        sale.ChangeAmount = change;

        if (items.Count == 0) throw new InvalidOperationException("Sale has no items.");

        await using var transaction = await _db.Database.BeginTransactionAsync();
        try
        {
            // lock products in consistent order
            var productIds = items.Select(i => i.ProductId).Distinct().OrderBy(id => id).ToList();
            var lockedMap = new Dictionary<Guid, Product>();
            foreach (var pid in productIds)
            {
                var locked = await LockProductAsync(pid);
                if (locked is null) throw new KeyNotFoundException("Product not found.");
                lockedMap[pid] = locked;
            }

            // validate stock
            foreach (var it in items)
            {
                var locked = lockedMap[it.ProductId];
                if (locked.CurrentStock < it.Quantity)
                    throw new InvalidOperationException($"Insufficient stock for product {it.ProductId}.");
            }

            // create stock movements (decrease) and update stock
            foreach (var it in items)
            {
                var locked = lockedMap[it.ProductId];
                locked.CurrentStock -= it.Quantity;
                _db.Products.Update(locked);

                var movement = new StockMovement
                {
                    ProductId = it.ProductId,
                    MovementType = StockMovementType.StockDecrease,
                    QuantityChange = -it.Quantity,
                    ReferenceType = "Sale",
                    ReferenceId = sale.Id,
                    Reason = "Sale checkout",
                    PerformedByUserId = performedByUserId
                };
                _db.StockMovements.Add(movement);
            }

            sale.Status = SaleStatus.Completed;
            sale.CompletedAt = DateTime.UtcNow;
            sale.UpdatedAt = DateTime.UtcNow;
            _db.Sales.Update(sale);

            await _db.SaveChangesAsync();

            await _loyalty.EarnForSaleAsync(sale, performedByUserId);

            var completer = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == performedByUserId);
            await _audit.LogAsync(performedByUserId, completer?.Username, "SaleCompleted", "Sale", sale.Id.ToString(), true,
                new { sale.SaleNumber, sale.TotalAmount, sale.PaidAmount });

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }

        return (await LoadAsync(sale.Id))!;
    }

    public async Task<Sale> CancelAsync(Guid saleId, CancelSaleRequest request, Guid performedByUserId)
    {
        var sale = await LoadAsync(saleId);
        if (sale is null) throw new KeyNotFoundException("Sale not found.");
        if (sale.Status == SaleStatus.Cancelled) return sale; // idempotent
        if (sale.Status == SaleStatus.Draft)
        {
            sale.Status = SaleStatus.Cancelled;
            sale.CancelledAt = DateTime.UtcNow;
            sale.CancelledByUserId = performedByUserId;
            sale.CancellationReason = request.Reason;
            sale.UpdatedAt = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            var canceller = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == performedByUserId);
            await _audit.LogAsync(performedByUserId, canceller?.Username, "SaleCancelled", "Sale", sale.Id.ToString(), true,
                new { sale.SaleNumber, Status = "Draft", request.Reason });

            return (await LoadAsync(sale.Id))!;
        }

        if (sale.Status != SaleStatus.Completed)
            throw new InvalidOperationException("Sale cannot be cancelled in its current status.");

        // Completed: reverse stock movements
        var movements = await _db.StockMovements
            .Where(m => m.ReferenceType == "Sale" && m.ReferenceId == sale.Id && m.MovementType == StockMovementType.StockDecrease)
            .ToListAsync();

        // guard duplicates
        foreach (var m in movements)
        {
            var already = await _db.StockMovements.AnyAsync(x => x.ReversesMovementId == m.Id);
            if (already) continue;
        }

        await using var transaction = await _db.Database.BeginTransactionAsync();
        try
        {
            var productIds = sale.Items.Select(i => i.ProductId).Distinct().OrderBy(id => id).ToList();
            foreach (var pid in productIds)
            {
                // lock
                await LockProductAsync(pid);
            }

            foreach (var m in movements)
            {
                var already = await _db.StockMovements.AnyAsync(x => x.ReversesMovementId == m.Id);
                if (already) continue;

                var original = await _db.StockMovements.AsNoTracking().FirstOrDefaultAsync(x => x.Id == m.Id);
                if (original is null) continue;

                var locked = await _db.Products.FindAsync(original.ProductId);
                // use tracked lock via find (already locked? ensure)
                var lockedRow = IsPostgres
                    ? (await _db.Products.FromSqlRaw("SELECT * FROM \"Products\" WHERE \"Id\" = {0} FOR UPDATE", original.ProductId).AsNoTracking().ToListAsync()).FirstOrDefault()
                    : await _db.Products.FindAsync(original.ProductId);

                if (lockedRow is null) throw new KeyNotFoundException("Product not found.");

                var tracked = await _db.Products.FindAsync(original.ProductId);
                if (tracked is null) throw new KeyNotFoundException("Product not found.");

                var reverseQty = -original.QuantityChange; // positive
                tracked.CurrentStock += reverseQty;
                _db.Products.Update(tracked);

                var reversal = new StockMovement
                {
                    ProductId = original.ProductId,
                    MovementType = StockMovementType.Reversal,
                    QuantityChange = reverseQty,
                    ReferenceType = "Sale",
                    ReferenceId = sale.Id,
                    Reason = "Sale cancellation reversal",
                    Notes = $"Reversal of movement {original.Id}",
                    PerformedByUserId = performedByUserId,
                    ReversesMovementId = original.Id
                };
                _db.StockMovements.Add(reversal);
            }

            sale.Status = SaleStatus.Cancelled;
            sale.CancelledAt = DateTime.UtcNow;
            sale.CancelledByUserId = performedByUserId;
            sale.CancellationReason = request.Reason;
            sale.UpdatedAt = DateTime.UtcNow;
            _db.Sales.Update(sale);

            await _db.SaveChangesAsync();

            await _loyalty.ReverseForSaleAsync(sale, performedByUserId);

            var canceller2 = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == performedByUserId);
            await _audit.LogAsync(performedByUserId, canceller2?.Username, "SaleCancelled", "Sale", sale.Id.ToString(), true,
                new { sale.SaleNumber, Status = "Completed", request.Reason });

            await transaction.CommitAsync();
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }

        return (await LoadAsync(sale.Id))!;
    }
}