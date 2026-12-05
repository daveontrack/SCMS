using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using SCMS.Api.Data;
using SCMS.Api.DTOs;
using SCMS.Api.Models;
using System.Security.Claims;

namespace SCMS.Api.Services;

public class PurchaseService : IPurchaseService
{
    private readonly AppDbContext _db;
    private readonly IAuditService _audit;
    private readonly IHttpContextAccessor _http;

    public PurchaseService(AppDbContext db, IAuditService audit, IHttpContextAccessor http)
    {
        _db = db;
        _audit = audit;
        _http = http;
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

    private static string NewNumber(string prefix) =>
        $"{prefix}-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid().ToString("N")[..6].ToUpperInvariant()}";

    public async Task<PurchaseOrder> CreateAsync(CreatePurchaseOrderRequest request, Guid createdByUserId)
    {
        if (request.Items is null || request.Items.Count == 0)
            throw new ArgumentException("At least one item is required.");

        var supplier = await _db.Suppliers.FindAsync(request.SupplierId);
        if (supplier is null)
            throw new KeyNotFoundException("Supplier not found.");

        foreach (var it in request.Items)
        {
            if (it.Quantity <= 0) throw new ArgumentException("Quantity must be greater than zero.");
            if (it.UnitCost < 0) throw new ArgumentException("Unit cost must be zero or greater.");
            var product = await _db.Products.FindAsync(it.ProductId);
            if (product is null) throw new KeyNotFoundException($"Product {it.ProductId} not found.");
        }

        var items = request.Items.Select(i => new PurchaseOrderItem
        {
            ProductId = i.ProductId,
            OrderedQuantity = i.Quantity,
            UnitCost = i.UnitCost,
            LineTotal = i.Quantity * i.UnitCost
        }).ToList();

        var subtotal = items.Sum(i => i.LineTotal);

        var po = new PurchaseOrder
        {
            PurchaseNumber = NewNumber("PO"),
            SupplierId = request.SupplierId,
            ExpectedDeliveryDate = request.ExpectedDeliveryDate,
            SupplierInvoiceNumber = request.InvoiceNumber,
            Reference = request.Reference,
            Notes = request.Notes,
            CreatedByUserId = createdByUserId,
            Status = PurchaseStatus.Draft,
            Subtotal = subtotal,
            DiscountAmount = 0m,
            TotalAmount = subtotal,
            Items = items
        };

        _db.PurchaseOrders.Add(po);
        await _db.SaveChangesAsync();

        var creator = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == createdByUserId);
        await _audit.LogAsync(createdByUserId, creator?.Username, "PurchaseCreated", "PurchaseOrder", po.Id.ToString(), true,
            new { po.PurchaseNumber, po.SupplierId, po.TotalAmount, po.Status });

        return po;
    }

    public async Task<PurchaseOrder?> GetByIdAsync(Guid id)
    {
        return await _db.PurchaseOrders
            .Include(p => p.Supplier)
            .Include(p => p.CreatedByUser)
            .Include(p => p.Items).ThenInclude(i => i.Product)
            .Include(p => p.Receivings).ThenInclude(r => r.Items)
            .FirstOrDefaultAsync(p => p.Id == id);
    }

    public async Task<(List<PurchaseOrder> Items, int TotalCount)> GetAllAsync(
        PurchaseStatus? status = null,
        Guid? supplierId = null,
        DateTime? from = null,
        DateTime? to = null,
        int page = 1,
        int pageSize = 20)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 100) pageSize = 100;

        var query = _db.PurchaseOrders
            .Include(p => p.Supplier)
            .Include(p => p.Items)
            .AsQueryable();

        if (status.HasValue) query = query.Where(p => p.Status == status.Value);
        if (supplierId.HasValue) query = query.Where(p => p.SupplierId == supplierId.Value);
        if (from.HasValue) { var f = from.Value.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(from.Value, DateTimeKind.Utc) : from.Value.ToUniversalTime(); query = query.Where(p => p.PurchaseDate >= f); }
        if (to.HasValue) { var t = to.Value.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(to.Value, DateTimeKind.Utc) : to.Value.ToUniversalTime(); query = query.Where(p => p.PurchaseDate <= t); }

        var total = await query.CountAsync();
        var items = await query
            .OrderByDescending(p => p.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, total);
    }

    public async Task<PurchaseOrder?> UpdateAsync(Guid id, UpdatePurchaseOrderRequest request)
    {
        var po = await _db.PurchaseOrders
            .Include(p => p.Items)
            .FirstOrDefaultAsync(p => p.Id == id);

        if (po is null) return null;
        if (po.Status != PurchaseStatus.Draft)
            throw new InvalidOperationException("Only draft purchases can be updated.");

        if (request.ExpectedDeliveryDate.HasValue) po.ExpectedDeliveryDate = request.ExpectedDeliveryDate;
        if (request.SupplierInvoiceNumber is not null) po.SupplierInvoiceNumber = request.SupplierInvoiceNumber;
        if (request.Reference is not null) po.Reference = request.Reference;
        if (request.Notes is not null) po.Notes = request.Notes;
        if (request.DiscountAmount.HasValue)
        {
            if (request.DiscountAmount.Value < 0) throw new ArgumentException("Discount cannot be negative.");
            po.DiscountAmount = request.DiscountAmount.Value;
            po.TotalAmount = po.Subtotal - po.DiscountAmount;
            if (po.TotalAmount < 0) throw new ArgumentException("Discount cannot exceed subtotal.");
        }

        po.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return await GetByIdAsync(id);
    }

    public async Task<PurchaseOrder> OrderAsync(Guid id)
    {
        var po = await _db.PurchaseOrders.Include(p => p.Items).FirstOrDefaultAsync(p => p.Id == id);
        if (po is null) throw new KeyNotFoundException("Purchase order not found.");
        if (po.Status != PurchaseStatus.Draft)
            throw new InvalidOperationException("Only draft purchases can be ordered.");
        if (po.Items is null || po.Items.Count == 0)
            throw new InvalidOperationException("Purchase has no items.");

        po.Status = PurchaseStatus.Ordered;
        po.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        var orderer = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == po.CreatedByUserId);
        await _audit.LogAsync(po.CreatedByUserId, orderer?.Username, "PurchaseOrdered", "PurchaseOrder", po.Id.ToString(), true,
            new { po.PurchaseNumber, po.Status });

        return (await GetByIdAsync(id))!;
    }

    public async Task<PurchaseOrder> ReceiveAsync(Guid purchaseOrderId, ReceivePurchaseRequest request, Guid performedByUserId, string? supplierDeliveryReference = null, string? notes = null)
    {
        if (request.Items is null || request.Items.Count == 0)
            throw new ArgumentException("At least one item is required.");

        var po = await _db.PurchaseOrders
            .Include(p => p.Items)
            .FirstOrDefaultAsync(p => p.Id == purchaseOrderId);

        if (po is null) throw new KeyNotFoundException("Purchase order not found.");
        if (po.Status == PurchaseStatus.Cancelled) throw new InvalidOperationException("Cannot receive a cancelled purchase order.");
        if (po.Status == PurchaseStatus.Draft) throw new InvalidOperationException("Purchase must be ordered before receiving.");
        if (po.Status == PurchaseStatus.Received) throw new InvalidOperationException("Purchase order is already fully received.");

        foreach (var req in request.Items)
        {
            if (req.Quantity <= 0) throw new ArgumentException("Quantity must be greater than zero.");
            var item = po.Items.FirstOrDefault(i => i.ProductId == req.ProductId);
            if (item is null) throw new KeyNotFoundException($"Product {req.ProductId} is not part of this purchase order.");
            var remaining = item.OrderedQuantity - item.ReceivedQuantity;
            if (req.Quantity > remaining)
                throw new InvalidOperationException($"Receive quantity exceeds outstanding quantity for product {req.ProductId}.");
        }

        await using var transaction = await _db.Database.BeginTransactionAsync();
        try
        {
            var receiving = new PurchaseReceiving
            {
                ReceivingNumber = NewNumber("RCV"),
                PurchaseId = po.Id,
                SupplierDeliveryReference = supplierDeliveryReference,
                Notes = notes,
                ReceivedByUserId = performedByUserId
            };

            var movements = new List<StockMovement>();

            foreach (var req in request.Items)
            {
                var item = po.Items.First(i => i.ProductId == req.ProductId);

                var locked = await LockProductAsync(item.ProductId);
                if (locked is null) throw new KeyNotFoundException("Product not found.");

                var newBalance = locked.CurrentStock + req.Quantity;

                var movement = new StockMovement
                {
                    ProductId = item.ProductId,
                    MovementType = StockMovementType.StockIncrease,
                    QuantityChange = req.Quantity,
                    ReferenceType = "PurchaseOrder",
                    ReferenceId = po.Id,
                    Reason = "Purchase received",
                    PerformedByUserId = performedByUserId
                };

                _db.StockMovements.Add(movement);
                await _db.SaveChangesAsync(); // get movement.Id

                locked.CurrentStock = newBalance;
                var tracked = await _db.Products.FindAsync(item.ProductId);
                if (tracked is null) throw new KeyNotFoundException("Product not found.");
                tracked.CurrentStock = newBalance;
                _db.Products.Update(tracked);

                item.ReceivedQuantity += req.Quantity;

                receiving.Items.Add(new PurchaseReceivingItem
                {
                    PurchaseItemId = item.Id,
                    QuantityReceived = req.Quantity,
                    UnitCostSnapshot = item.UnitCost,
                    InventoryMovementId = movement.Id
                });

                movements.Add(movement);
            }

            var allReceived = po.Items.All(i => i.ReceivedQuantity >= i.OrderedQuantity);
            po.Status = allReceived ? PurchaseStatus.Received : PurchaseStatus.PartiallyReceived;
            po.UpdatedAt = DateTime.UtcNow;

            _db.PurchaseReceivings.Add(receiving);
            await _db.SaveChangesAsync();

            var receiver = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == performedByUserId);
            await _audit.LogAsync(performedByUserId, receiver?.Username, "PurchaseReceivingRecorded", "PurchaseOrder", po.Id.ToString(), true,
                new { ReceivingNumber = receiving.ReceivingNumber, Status = po.Status, ItemCount = receiving.Items.Count });

            await transaction.CommitAsync();

            return (await GetByIdAsync(po.Id))!;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<bool> CancelAsync(Guid purchaseOrderId)
    {
        var po = await _db.PurchaseOrders.FindAsync(purchaseOrderId);
        if (po is null) return false;
        if (po.Status == PurchaseStatus.Received)
            throw new InvalidOperationException("Cannot cancel a fully received purchase order.");
        if (po.Status == PurchaseStatus.PartiallyReceived)
            throw new InvalidOperationException("Cannot cancel a partially received purchase order. Reverse inventory movements first.");
        if (po.Status == PurchaseStatus.Cancelled)
            return true;

        po.Status = PurchaseStatus.Cancelled;
        po.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();

        var (uid, uname) = CurrentUser();
        await _audit.LogAsync(uid ?? po.CreatedByUserId, uname, "PurchaseCancelled", "PurchaseOrder", po.Id.ToString(), true,
            new { po.PurchaseNumber });

        return true;
    }

    public async Task<List<PurchaseReceiving>> GetReceivingsAsync(Guid purchaseOrderId)
    {
        return await _db.PurchaseReceivings
            .Where(r => r.PurchaseId == purchaseOrderId)
            .Include(r => r.ReceivedByUser)
            .Include(r => r.Items)
            .OrderByDescending(r => r.ReceivedAt)
            .ToListAsync();
    }
}