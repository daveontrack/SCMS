# SCMS Phase 6 – Sales Management, Point of Sale & Payments: Implementation Plan

Status: PLAN ONLY. No code, migration, or database changes have been made.

## A. Database design

### Sale
- Id (uuid, PK)
- SaleNumber (string(50), unique)
- CustomerId (uuid?, FK Customers, Restrict, nullable for walk-in)
- Status (enum: Draft/Completed/Cancelled, stored string(20))
- Subtotal (numeric(18,2))
- DiscountAmount (numeric(18,2))
- TaxAmount (numeric(18,2), default 0; only if tax config approved — Phase 6 keeps 0 unless added)
- TotalAmount (numeric(18,2))
- PaidAmount (numeric(18,2))
- ChangeAmount (numeric(18,2))
- Notes (string(1000)?)
- SoldByUserId (uuid, FK Users, Restrict)
- CancelledByUserId (uuid?, FK Users, Restrict)
- CancellationReason (string(500)?)
- CreatedAt (timestamptz, default NOW())
- CompletedAt (timestamptz?)
- CancelledAt (timestamptz?)
- UpdatedAt (timestamptz)

Indexes: (Status), (CustomerId), (SoldByUserId), (CreatedAt), unique (SaleNumber).

### SaleItem
- Id (uuid, PK)
- SaleId (uuid, FK Sales, Cascade)
- ProductId (uuid, FK Products, Restrict)
- ProductNameSnapshot (string(200))
- Sku (string(50))
- Unit (string(20))
- Quantity (numeric(18,3))
- UnitPrice (numeric(18,2))
- UnitCostSnapshot (numeric(18,2)?)
- DiscountAmount (numeric(18,2))
- LineTotal (numeric(18,2))
- CreatedAt (timestamptz)

Indexes: (SaleId), (ProductId).

### Payment
- Id (uuid, PK)
- SaleId (uuid, FK Sales, Cascade)
- PaymentMethod (enum: Cash/BankTransfer/Telebirr/Chapa, stored string(20))
- Amount (numeric(18,2))
- ReferenceNumber (string(100)?)
- PaymentStatus (enum: Pending/Completed/Failed, stored string(20))
- ReceivedByUserId (uuid, FK Users, Restrict)
- PaidAt (timestamptz)
- CreatedAt (timestamptz)

Indexes: (SaleId), (PaymentMethod), (PaymentStatus).

### Relationships
- Sale 1..* SaleItem (cascade delete items with sale; sales themselves never silently deleted).
- Sale 1..* Payment (cascade).
- Sale *..1 Customer (nullable, restrict).
- Sale *..1 User (sold by, cancelled by).

### Historical snapshots
SaleItem stores ProductNameSnapshot, Sku, Unit, UnitPrice, UnitCostSnapshot so historical receipts remain accurate after product edits. Prices are always resolved from Product.SellingPrice on the server at add-item time.

## B. Sale statuses
- Draft: editable cart.
- Completed: finalized; items/payments locked (no edits).
- Cancelled: terminal; history preserved; stock restored.

Transitions:
- Draft -> Completed (via /complete, requires sufficient payments and stock).
- Draft -> Cancelled (via /cancel).
- Completed -> Cancelled (via /cancel, triggers reversal).
- No other transitions. Completed cannot be edited. Cancelled is terminal.

## C. Checkout workflow
1. POST /sales creates Draft sale (optional CustomerId, Notes).
2. POST /sales/{id}/items adds product by ProductId + Quantity; server resolves price from Product, validates active product, quantity > 0, calculates line total; updates Sale.Subtotal/TotalAmount.
3. DELETE /sales/{id}/items/{itemId} removes a draft item and recalculates totals.
4. PUT /sales/{id} updates customer/notes/discount on Draft only.
5. POST /sales/{id}/payments records a payment (method, amount, reference). Validates amount > 0. For Cash, overpayment allowed with change computed at complete; for non-cash, amount cannot exceed outstanding unless explicitly handled. PaymentStatus defaults Completed for Cash/BankTransfer recorded by staff; external methods recorded as Pending until verified (Phase 6 treats recorded references as unverified by default? Decision: record as Completed for staff-recorded reference payments to support POS, but document that no gateway verification occurs).
6. POST /sales/{id}/complete:
   - Validates status Draft.
   - Recomputes Subtotal/TotalAmount from items (authoritative).
   - Validates PaidAmount >= TotalAmount (cash change = PaidAmount - TotalAmount).
   - Locks product rows (FOR UPDATE) for all items.
   - Validates stock availability for each item (CurrentStock >= Quantity).
   - Creates StockMovement (StockDecrease) per item with ReferenceType=Sale, ReferenceId=Sale.Id via existing InventoryService pattern (direct in transaction, consistent with PurchaseService).
   - Updates Product.CurrentStock.
   - Sets Status=Completed, CompletedAt=now, PaidAmount, ChangeAmount.
   - All in one DB transaction; rollback on any failure.
   - Idempotency: if already Completed, return current (no second deduction) — guard by status check before transaction.
7. POST /sales/{id}/cancel:
   - Draft: set Cancelled, CancelledAt, CancelledByUserId, reason; no stock change.
   - Completed: reverse each sale's stock movements via existing Reversal pattern (Reversal movement with ReversesMovementId), but since sale created multiple movements, reverse each StockMovement. Guard against duplicate reversal (check existing reversal per movement).
   - Preserve payments; mark sale Cancelled. Do not claim refund processed.
   - Idempotency: if already Cancelled, return.

## D. Concurrency and transaction safety
- Use EF Core transaction (BeginTransactionAsync) around complete/cancel.
- PostgreSQL: lock product rows with `SELECT ... FROM "Products" WHERE "Id" = {0} FOR UPDATE` (existing pattern) before stock checks.
- Unique SaleNumber prevents duplicate sales.
- Status check at start of complete prevents duplicate checkout; combined with transaction + row locks.
- InMemory tests cannot prove locking; manual/PostgreSQL verification required.

## E. Payment design
- Methods: Cash, BankTransfer, Telebirr, Chapa.
- Split payments: multiple Payment rows per Sale.
- Amount > 0 validated.
- Underpayment: complete rejected if PaidAmount < TotalAmount.
- Overpayment: allowed only for Cash; ChangeAmount = PaidAmount - TotalAmount. For non-cash, if total payments exceed TotalAmount, reject (no change).
- External references: store ReferenceNumber; no gateway verification (documented limitation).
- PaymentStatus: Completed (default for recorded), Pending/Failed for future gateway.

## F. Authorization
- Administrator: full.
- Manager: view, create, complete, cancel.
- Cashier: create, add items, record payments, complete (no cancel).
- InventoryStaff: view only (no create/complete/cancel/payments).

Controller-level [Authorize]; per-action [Authorize(Roles=...)].

## G. API endpoints
- GET /api/v1/sales (filters: status, customerId, from, to, saleNumber; pagination)
- GET /api/v1/sales/{id}
- POST /api/v1/sales
- PUT /api/v1/sales/{id}
- POST /api/v1/sales/{id}/items
- DELETE /api/v1/sales/{id}/items/{itemId}
- POST /api/v1/sales/{id}/payments
- GET /api/v1/sales/{id}/payments
- POST /api/v1/sales/{id}/complete
- POST /api/v1/sales/{id}/cancel
- GET /api/v1/sales/{id}/receipt

Follow existing response patterns (Ok/Created/NotFound/Conflict/BadRequest).

## H. DTOs
CreateSaleRequest { CustomerId?, Notes? }
UpdateSaleRequest { CustomerId?, Notes?, DiscountAmount? }
AddSaleItemRequest { ProductId, Quantity }
CreatePaymentRequest { PaymentMethod, Amount, ReferenceNumber? }
CancelSaleRequest { Reason }
SaleItemResponse { Id, ProductId, ProductNameSnapshot, Sku, Unit, Quantity, UnitPrice, DiscountAmount, LineTotal }
PaymentResponse { Id, PaymentMethod, Amount, ReferenceNumber, PaymentStatus, ReceivedByUserId, PaidAt }
SaleResponse { Id, SaleNumber, CustomerId, CustomerName?, Status, Subtotal, DiscountAmount, TaxAmount, TotalAmount, PaidAmount, ChangeAmount, Notes, SoldByUserId, CreatedAt, CompletedAt, CancelledAt, Items[], Payments[] }
ReceiptResponse { SaleNumber, CreatedAt, Items[], Subtotal, DiscountAmount, TotalAmount, PaidAmount, ChangeAmount, Payments[] }

## I. Testing plan
Automated (InMemory, regression):
- Draft creation, walk-in and customer.
- Invalid product/quantity.
- Server-side price calculation.
- Discount.
- Status transitions.
- Cash/bank/telebirr/chapa payment recording.
- Split payments.
- Underpayment rejection.
- Overpayment/change.
- Invalid payment amount.
- Checkout reduces stock; insufficient stock conflict.
- Duplicate completion no double deduction.
- Rollback on failure.
- Draft/completed cancellation; duplicate cancellation rejection.
- Authorization (roles).
- Receipt retrieval.

PostgreSQL (manual/verified):
- Concurrent checkout oversell prevention.
- Transaction rollback.
- Row locking.

## J. Migration
- Additive migration `AddSalesAndPayments` creating Sales, SaleItems, Payments tables.
- Preserve all existing migrations/data.
- numeric(18,2) money, numeric(18,3) quantities.
- FKs, indexes, unique constraints as above.

## K. Risks and safeguards
- Duplicate checkout: guarded by status check + transaction.
- Negative stock: validated under row lock.
- Historical integrity: snapshots on SaleItem.
- Refunds not implemented: cancellation preserves payments; no refund claim.
- External payments unverified: documented.

## L. Implementation sequence
1. Add entities + DbContext config.
2. DTOs + validation.
3. Service interface/implementation (SaleService).
4. Controller with RBAC.
5. Migration + apply to Supabase.
6. Tests.
7. Documentation report.
8. Verify build/tests/manual.

Stop after plan; await approval.