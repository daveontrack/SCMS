# SCMS Phase 6 – Sales Management, Point of Sale & Payments

## Implemented features
- Draft sale creation (walk-in or customer).
- Add/remove items with server-authoritative pricing.
- Discount handling.
- Payment recording: Cash, BankTransfer, Telebirr, Chapa; split payments.
- Underpayment rejection; overpayment/change handling for cash.
- Atomic checkout with inventory deduction and row locking.
- Idempotent checkout (duplicate completion does not double-deduct).
- Sale cancellation (draft and completed) with inventory reversal.
- Receipt retrieval.
- Role-based authorization.

## Database design
- `Sales`: SaleNumber (unique), CustomerId FK, Status, Subtotal, DiscountAmount, TaxAmount, TotalAmount, PaidAmount, ChangeAmount, Notes, SoldByUserId, CancelledByUserId, CancellationReason, CreatedAt, CompletedAt, CancelledAt, UpdatedAt.
- `SaleItems`: SaleId FK (cascade), ProductId FK (restrict), ProductNameSnapshot, Sku, Unit, Quantity, UnitPrice, UnitCostSnapshot, DiscountAmount, LineTotal, CreatedAt.
- `Payments`: SaleId FK (cascade), PaymentMethod, Amount, ReferenceNumber, PaymentStatus, ReceivedByUserId FK, PaidAt, CreatedAt.
- Money numeric(18,2); quantities numeric(18,3).

## API endpoints
- GET /api/v1/sales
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

## Payment and checkout workflows
1. Create draft sale.
2. Add items (server resolves prices).
3. Record payments (one or more).
4. Complete: validates payment totals, locks product rows, checks stock, creates StockDecrease movements (ReferenceType=Sale), updates stock, marks Completed, computes change.
5. All in one transaction; rollback on failure.

## Cancellation workflow
- Draft: mark Cancelled.
- Completed: reverse each sale stock movement (Reversal, ReversesMovementId), restore stock, mark Cancelled. Payments preserved. No refund claim.

## Authorization matrix
- Administrator: full.
- Manager: view, create, complete, cancel.
- Cashier: create, add items, pay, complete.
- InventoryStaff: view only.

## Migration details
- `AddSalesAndPayments` applied to Supabase. Additive; no existing tables dropped.

## Test results
- Build: 0 errors.
- Tests: 94 passed, 0 failed (84 previous + 10 new sale tests).

## PostgreSQL verification results
- Manual end-to-end against Supabase: sale created, item added (3x15=45), paid 50, completed (status Completed), stock 10->7, receipt OK, cancel restored stock to 10.
- Reconciliation: no mismatches.
- Test data cleaned.

## Build results
- `dotnet build SCMS.sln`: 0 errors, 0 warnings.

## Remaining limitations
- No real Telebirr/Chapa gateway verification; references recorded as completed payments without external confirmation.
- No refund processing; cancellation preserves payment history but does not refund.
- No tax calculation (TaxAmount defaults 0).
- Concurrency/locking verified manually; InMemory tests cannot prove PostgreSQL locking.