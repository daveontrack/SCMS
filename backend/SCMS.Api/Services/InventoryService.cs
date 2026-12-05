using Microsoft.EntityFrameworkCore;
using SCMS.Api.Data;
using SCMS.Api.DTOs;
using SCMS.Api.Models;

namespace SCMS.Api.Services;

public class InventoryService : IInventoryService
{
    private readonly AppDbContext _db;
    private readonly IAuditService _audit;

    public InventoryService(AppDbContext db, IAuditService audit)
    {
        _db = db;
        _audit = audit;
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
        return await _db.Products.FindAsync(productId);
    }

    public async Task<StockResponse?> GetStockAsync(Guid productId)
    {
        var product = await _db.Products.FindAsync(productId);
        if (product is null) return null;
        return MapStock(product);
    }

    public async Task<(List<StockResponse> Items, int TotalCount)> GetStockListAsync(
        Guid? categoryId = null,
        bool? lowStockOnly = null,
        bool? isActive = null,
        int page = 1,
        int pageSize = 20)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 100) pageSize = 100;

        var query = _db.Products.AsQueryable();
        if (categoryId.HasValue) query = query.Where(p => p.CategoryId == categoryId.Value);
        if (isActive.HasValue) query = query.Where(p => p.IsActive == isActive.Value);
        if (lowStockOnly == true)
        {
            query = query.Where(p => p.LowStockThreshold.HasValue && p.CurrentStock <= p.LowStockThreshold.Value);
        }

        var total = await query.CountAsync();
        var items = await query.OrderBy(p => p.Name).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return (items.Select(MapStock).ToList(), total);
    }

    public async Task<(List<StockMovementResponse> Items, int TotalCount)> GetMovementsAsync(
        Guid? productId = null,
        StockMovementType? movementType = null,
        DateTime? from = null,
        DateTime? to = null,
        Guid? performedBy = null,
        int page = 1,
        int pageSize = 20)
    {
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 20;
        if (pageSize > 100) pageSize = 100;

        var query = _db.StockMovements.Include(m => m.Product).Include(m => m.PerformedByUser).AsQueryable();
        if (productId.HasValue) query = query.Where(m => m.ProductId == productId.Value);
        if (movementType.HasValue) query = query.Where(m => m.MovementType == movementType.Value);
        if (from.HasValue) { var f = from.Value.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(from.Value, DateTimeKind.Utc) : from.Value.ToUniversalTime(); query = query.Where(m => m.CreatedAt >= f); }
        if (to.HasValue) { var t = to.Value.Kind == DateTimeKind.Unspecified ? DateTime.SpecifyKind(to.Value, DateTimeKind.Utc) : to.Value.ToUniversalTime(); query = query.Where(m => m.CreatedAt <= t); }
        if (performedBy.HasValue) query = query.Where(m => m.PerformedByUserId == performedBy.Value);

        var total = await query.CountAsync();
        var items = await query.OrderByDescending(m => m.CreatedAt).Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();
        return (items.Select(MapMovement).ToList(), total);
    }

    public async Task<StockMovementResponse> RecordMovementAsync(CreateStockMovementRequest request, Guid performedByUserId)
    {
        if (request.Quantity == 0)
            throw new ArgumentException("Quantity must not be zero.");

        var product = await _db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == request.ProductId);
        if (product is null)
            throw new KeyNotFoundException("Product not found.");

        // Determine signed quantity change.
        decimal signed;
        var type = request.MovementType;
        if (type == StockMovementType.StockCorrection)
        {
            signed = request.Quantity; // signed input
            if (signed == 0) throw new ArgumentException("Quantity must not be zero.");
        }
        else
        {
            if (request.Quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero.");
            signed = type switch
            {
                StockMovementType.OpeningStock => request.Quantity,
                StockMovementType.StockIncrease => request.Quantity,
                StockMovementType.StockReturn => request.Quantity,
                StockMovementType.StockDecrease => -request.Quantity,
                StockMovementType.DamagedGoods => -request.Quantity,
                StockMovementType.ExpiredGoods => -request.Quantity,
                _ => throw new ArgumentException("Unsupported movement type.")
            };
        }

        // Inactive product rule.
        if (!product.IsActive && type != StockMovementType.StockCorrection)
            throw new InvalidOperationException("Cannot record movement for an inactive product.");

        // Reason required for certain types.
        if ((type == StockMovementType.StockCorrection || type == StockMovementType.DamagedGoods || type == StockMovementType.ExpiredGoods)
            && string.IsNullOrWhiteSpace(request.Reason))
            throw new ArgumentException("Reason is required for this movement type.");

        // Opening stock guard.
        if (type == StockMovementType.OpeningStock)
        {
            var hasMovements = await _db.StockMovements.AnyAsync(m => m.ProductId == product.Id);
            if (hasMovements)
                throw new InvalidOperationException("Opening stock has already been recorded for this product.");
        }

        await using var transaction = await _db.Database.BeginTransactionAsync();
        try
        {
            var locked = await LockProductAsync(product.Id);
            if (locked is null)
                throw new KeyNotFoundException("Product not found.");

            var newBalance = locked.CurrentStock + signed;
            if (newBalance < 0)
                throw new InvalidOperationException("Insufficient stock: operation would result in negative stock.");

            var movement = new StockMovement
            {
                ProductId = product.Id,
                MovementType = type,
                QuantityChange = signed,
                ReferenceType = request.ReferenceType,
                ReferenceId = request.ReferenceId,
                Reason = request.Reason,
                Notes = request.Notes,
                PerformedByUserId = performedByUserId
            };

            _db.StockMovements.Add(movement);
            locked.CurrentStock = newBalance;
            _db.Products.Update(locked);

            await _db.SaveChangesAsync();

            var actor = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == performedByUserId);
            var actionName = type switch
            {
                StockMovementType.StockCorrection => "StockCorrected",
                StockMovementType.DamagedGoods => "DamagedStockRecorded",
                StockMovementType.ExpiredGoods => "ExpiredStockRecorded",
                _ => "StockAdjusted"
            };
            await _audit.LogAsync(performedByUserId, actor?.Username, actionName, "StockMovement", movement.Id.ToString(), true,
                new { ProductId = product.Id, MovementType = type, QuantityChange = signed });

            await transaction.CommitAsync();

            // Reload with navigation.
            await _db.Entry(movement).Reference(m => m.Product).LoadAsync();
            await _db.Entry(movement).Reference(m => m.PerformedByUser).LoadAsync();
            return MapMovement(movement);
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<StockMovementResponse> ReverseMovementAsync(Guid movementId, string reason, Guid performedByUserId)
    {
        if (string.IsNullOrWhiteSpace(reason))
            throw new ArgumentException("Reason is required.");

        var original = await _db.StockMovements.AsNoTracking().Include(m => m.Product).FirstOrDefaultAsync(m => m.Id == movementId);
        if (original is null)
            throw new KeyNotFoundException("Movement not found.");

        if (original.MovementType == StockMovementType.Reversal)
            throw new ArgumentException("Cannot reverse a reversal.");

        var alreadyReversed = await _db.StockMovements.AnyAsync(m => m.ReversesMovementId == movementId);
        if (alreadyReversed)
            throw new InvalidOperationException("This movement has already been reversed.");

        await using var transaction = await _db.Database.BeginTransactionAsync();
        try
        {
            var locked = await LockProductAsync(original.ProductId);
            if (locked is null)
                throw new KeyNotFoundException("Product not found.");

            var reverseQty = -original.QuantityChange;
            var newBalance = locked.CurrentStock + reverseQty;
            if (newBalance < 0)
                throw new InvalidOperationException("Reversal would result in negative stock.");

            var reversal = new StockMovement
            {
                ProductId = original.ProductId,
                MovementType = StockMovementType.Reversal,
                QuantityChange = reverseQty,
                Reason = reason,
                Notes = $"Reversal of movement {original.Id}",
                PerformedByUserId = performedByUserId,
                ReversesMovementId = original.Id,
                ReferenceType = "StockMovement",
                ReferenceId = original.Id
            };

            _db.StockMovements.Add(reversal);
            locked.CurrentStock = newBalance;
            _db.Products.Update(locked);

            await _db.SaveChangesAsync();

            var revActor = await _db.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == performedByUserId);
            await _audit.LogAsync(performedByUserId, revActor?.Username, "StockReversed", "StockMovement", reversal.Id.ToString(), true,
                new { OriginalMovementId = original.Id, QuantityChange = reverseQty });

            await transaction.CommitAsync();

            await _db.Entry(reversal).Reference(m => m.Product).LoadAsync();
            await _db.Entry(reversal).Reference(m => m.PerformedByUser).LoadAsync();
            return MapMovement(reversal);
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<StockResponse> SetLowStockThresholdAsync(Guid productId, decimal? threshold)
    {
        if (threshold.HasValue && threshold.Value < 0)
            throw new ArgumentException("Threshold must be non-negative.");

        var product = await _db.Products.FindAsync(productId);
        if (product is null)
            throw new KeyNotFoundException("Product not found.");

        product.LowStockThreshold = threshold;
        product.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync();
        return MapStock(product);
    }

    public async Task<List<StockResponse>> GetLowStockAsync()
    {
        var items = await _db.Products
            .Where(p => p.IsActive && p.LowStockThreshold.HasValue && p.CurrentStock <= p.LowStockThreshold.Value)
            .OrderBy(p => p.Name)
            .ToListAsync();
        return items.Select(MapStock).ToList();
    }

    public async Task<List<ReconciliationResponse>> ReconcileAsync()
    {
        var products = await _db.Products.OrderBy(p => p.Name).ToListAsync();
        var result = new List<ReconciliationResponse>();
        foreach (var p in products)
        {
            var ledgerSum = await _db.StockMovements
                .Where(m => m.ProductId == p.Id)
                .SumAsync(m => (decimal?)m.QuantityChange) ?? 0m;

            var diff = ledgerSum - p.CurrentStock;
            result.Add(new ReconciliationResponse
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

    private static StockResponse MapStock(Product p) => new()
    {
        ProductId = p.Id,
        Sku = p.Sku,
        Name = p.Name,
        Unit = p.Unit,
        CurrentStock = p.CurrentStock,
        LowStockThreshold = p.LowStockThreshold,
        IsLowStock = p.LowStockThreshold.HasValue && p.CurrentStock <= p.LowStockThreshold.Value,
        IsActive = p.IsActive
    };

    private static StockMovementResponse MapMovement(StockMovement m) => new()
    {
        Id = m.Id,
        ProductId = m.ProductId,
        ProductName = m.Product?.Name ?? string.Empty,
        Sku = m.Product?.Sku ?? string.Empty,
        MovementType = m.MovementType,
        QuantityChange = m.QuantityChange,
        ReferenceType = m.ReferenceType,
        ReferenceId = m.ReferenceId,
        Reason = m.Reason,
        Notes = m.Notes,
        PerformedByUserId = m.PerformedByUserId,
        PerformedByName = m.PerformedByUser?.FullName,
        ReversesMovementId = m.ReversesMovementId,
        CreatedAt = m.CreatedAt
    };
}
