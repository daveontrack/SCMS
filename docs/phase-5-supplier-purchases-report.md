# SCMS Phase 5 – Supplier Purchases & Stock Receiving

## Implemented features
- Purchase order management (create, list, get, update, order, cancel).
- Purchase items with ordered/received quantities, unit cost, line total.
- Partial and complete receiving with receiving history.
- Automatic inventory increase via stock movements (StockIncrease, ReferenceType=PurchaseOrder).
- Purchase status transitions: Draft -> Ordered -> PartiallyReceived -> Received; Cancelled.
- Role-based authorization at API level.

## Database entities and relationships
- `PurchaseOrders`: Id, PurchaseNumber (unique), SupplierId FK, Status, PurchaseDate, ExpectedDeliveryDate, SupplierInvoiceNumber, Reference, Notes, Subtotal, DiscountAmount, TotalAmount, CreatedByUserId FK, CreatedAt, UpdatedAt.
- `PurchaseOrderItems`: Id, PurchaseOrderId FK (cascade), ProductId FK (restrict), OrderedQuantity, ReceivedQuantity, UnitCost, LineTotal, CreatedAt, UpdatedAt.
- `PurchaseReceivings`: Id, ReceivingNumber (unique), PurchaseId FK (cascade), ReceivedAt, SupplierDeliveryReference, Notes, ReceivedByUserId FK (restrict), CreatedAt.
- `PurchaseReceivingItems`: Id, PurchaseReceivingId FK (cascade), PurchaseItemId FK (restrict), QuantityReceived, UnitCostSnapshot, InventoryMovementId (nullable), CreatedAt.
- Monetary columns numeric(18,2); quantities numeric(18,3).

## Migration details
- `20261205161551_AddInventoryManagement` (Phase 4) and earlier remain untouched.
- `20261205170000_AddPurchases` created PurchaseOrders/PurchaseOrderItems.
- `20261205175554_UpdatePurchasesSchema` added PurchaseNumber, Subtotal/DiscountAmount/TotalAmount, LineTotal, UpdatedAt, ReceivedQuantity, PurchaseReceivings/PurchaseReceivingItems; renamed columns.
- All migrations applied to Supabase; no data dropped.

## API endpoints
- GET /api/v1/purchases (filter status/supplier/from/to, pagination)
- GET /api/v1/purchases/{id}
- POST /api/v1/purchases
- PUT /api/v1/purchases/{id}
- POST /api/v1/purchases/{id}/order
- POST /api/v1/purchases/{id}/receive
- POST /api/v1/purchases/{id}/cancel
- GET /api/v1/purchases/{id}/receivings

## Workflows
1. Create purchase (Draft) -> backend calculates line totals and total.
2. Order (Draft -> Ordered).
3. Receive partial/complete quantities -> validates outstanding, creates receiving record + stock movements, updates stock and status atomically in one transaction.
4. Cancel allowed only for Draft/Ordered (no received stock silently removed).

## Permission matrix
- Administrator: full.
- Manager: create, update, order, cancel, receive, view.
- InventoryStaff: view, receive.
- Cashier: view only (no create/cancel/receive).

## Test results
- Build: 0 errors.
- Tests: 84 passed, 0 failed (79 previous + 5 new purchase tests).

## PostgreSQL verification results
- Manual end-to-end against Supabase: Draft->Ordered->PartiallyReceived->Received; stock +12 then +20; receiving record with InventoryMovementId; duplicate receive 409; over-receive 409; cancel then receive 409.
- Reconciliation: no product stock/ledger mismatches.
- Test data cleaned; no leftover P5 records.

## Known limitations
- Purchase edits only allowed in Draft status.
- Receiving records use a single transaction; concurrent receives serialized by row locks (FOR UPDATE) on products.
- No sales/payment modules (out of scope).