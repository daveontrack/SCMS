# SCMS Phase 9.6 – Inventory Readiness Report

## Exact endpoints confirmed from InventoryController

### GET /api/v1/inventory/stock
- Query: productId?, categoryId?, lowStock?, isActive?, page=1, pageSize=20
- Response: StockResponse or { items, page, pageSize, totalCount }
- Auth: any authenticated

### GET /api/v1/inventory/stock/{productId}
- Path: productId guid
- Response: StockResponse
- Auth: any authenticated

### GET /api/v1/inventory/movements
- Query: productId?, movementType?, from?, to?, performedBy?, page=1, pageSize=20
- Response: { items: StockMovementResponse[], page, pageSize, totalCount }
- Auth: Administrator, Manager, InventoryStaff

### POST /api/v1/inventory/adjustments
- Body: CreateStockMovementRequest
- Response: StockMovementResponse (201)
- Auth: Administrator, Manager, InventoryStaff

### POST /api/v1/inventory/movements/{id}/reverse
- Body: ReverseStockMovementRequest
- Response: StockMovementResponse (201)
- Auth: Administrator, Manager

### GET /api/v1/inventory/low-stock
- Response: List<StockResponse>
- Auth: any authenticated

### PUT /api/v1/inventory/thresholds/{productId}
- Body: SetLowStockThresholdRequest
- Response: StockResponse
- Auth: Administrator, Manager

### GET /api/v1/inventory/reconcile
- Response: List<ReconciliationResponse>
- Auth: Administrator, Manager

## DTOs
- CreateStockMovementRequest: ProductId Guid, MovementType StockMovementType, Quantity decimal, ReferenceType string?, ReferenceId Guid?, Reason string?, Notes string?
- ReverseStockMovementRequest: Reason string (3-500)
- SetLowStockThresholdRequest: LowStockThreshold decimal?
- StockResponse: ProductId, Sku, Name, Unit, CurrentStock, LowStockThreshold, IsLowStock, IsActive
- StockMovementResponse: Id, ProductId, ProductName, Sku, MovementType, QuantityChange, ReferenceType, ReferenceId, Reason, Notes, PerformedByUserId, PerformedByName, ReversesMovementId, CreatedAt
- ReconciliationResponse: ProductId, Sku, Name, LedgerBalance, CachedBalance, Difference, Status

## Authorization matrix
- Stock read: any authenticated (Cashier allowed).
- Movements: Admin/Manager/InventoryStaff.
- Adjustments: Admin/Manager/InventoryStaff.
- Reverse: Admin/Manager.
- Thresholds: Admin/Manager.
- Reconcile: Admin/Manager.

## Inventory valuation
- No dedicated valuation endpoint.
- Reconciliation uses ledger/cached balances only.
- Cost price available in ProductResponse but not in StockResponse. Cost info not protected beyond auth.

## Business rules
- StockMovement authoritative.
- Product.CurrentStock cached.
- Negative stock prevented by DB check.
- Reversals preserve audit trail (ReversesMovementId).
- Reconciliation detects differences.