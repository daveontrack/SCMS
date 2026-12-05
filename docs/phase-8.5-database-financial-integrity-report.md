# SCMS Phase 8.5 – Database & Financial Integrity Report

## 1. Executive summary
Phase 8.5 reviewed database relationships, financial calculations, inventory consistency, and concurrency safeguards. Existing architecture already used decimal monetary types, transactional stock updates, and PostgreSQL row locking. This phase added additive database check constraints to enforce non-negative/positive monetary values and quantities, and verified migration application against Supabase. No existing data was modified or deleted. All 118 regression tests pass and build succeeds.

## 2. Database integrity inspection
### Entities and relationships
- Users, Categories, Products, Customers, Suppliers, StockMovements, PurchaseOrders, PurchaseOrderItems, PurchaseReceivings, PurchaseReceivingItems, Sales, SaleItems, Payments, AuditLogs.
- Foreign keys use Restrict for product/user/supplier/customer references to preserve history; Cascade for child line items/receivings.
- AuditLog.UserId uses SetNull to preserve audit history after user deletion.

### Unique constraints
- Category.Name, Product.Sku, Supplier.Name, SaleNumber, PurchaseNumber, ReceivingNumber, Username, Email, StockMovement.ReversesMovementId (filtered).

### Numeric precision
- Money: numeric(18,2). Quantities: numeric(18,3). All C# decimal.

### Check constraints (before)
- Products: CurrentStock >= 0, LowStockThreshold >= 0 or null, QuantityChange <> 0 (StockMovements).
- Missing: cost/selling price, sale/purchase totals, payment amounts, quantities positivity at DB level.

### Delete behaviors
- Restrict prevents deleting referenced products/customers/suppliers/users.
- Cascade removes child sale items/payments/receiving items with parent.

## 3. Financial integrity inspection
### Formulas
- SaleItem.LineTotal = Quantity * UnitPrice (set on add item).
- Sale.Subtotal = sum SaleItem.LineTotal.
- Sale.TotalAmount = Subtotal - DiscountAmount + TaxAmount (min 0).
- Sale.PaidAmount = sum completed payments.
- PurchaseOrder.Subtotal = sum item LineTotal; TotalAmount = Subtotal - DiscountAmount.
- PurchaseReceivingItem.UnitCostSnapshot captures historical cost.

### Payment validation
- Payment amount must be > 0.
- Non-cash payments cannot exceed outstanding amount.
- Cash overpayment allowed; change calculated.

### Completed sale requirements
- CompleteAsync requires paid >= total and sufficient cash for change.
- Stock deduction and status update in transaction.

### Cancelled transactions
- Draft sale cancellation sets status Cancelled without stock changes.
- Completed sale cancellation reverses stock movements and records reversal.

## 4. Inventory consistency inspection
- StockMovement is authoritative ledger.
- Product.CurrentStock updated atomically within transactions.
- Reconciliation endpoint compares cached stock to ledger.
- Negative stock prevented at app and DB (check constraint).
- Duplicate reversal prevented by unique index on ReversesMovementId.
- Reversal chains prevented (cannot reverse a reversal).

## 5. Concurrency and transaction inspection
- LockProductAsync uses SELECT ... FOR UPDATE on PostgreSQL.
- Inventory adjustment, purchase receiving, sale completion lock products in consistent order.
- Failed operations roll back via transaction catch.
- Duplicate completion: idempotent if already Completed.
- InMemory tests ignore transactions (warning suppressed); PostgreSQL behavior verified structurally via migration and manual smoke.

## 6. Defects discovered
- Missing DB-level check constraints for monetary/quantity positivity and non-negativity (fixed).
- No additional critical defects found in transaction logic.

## 7. Changes implemented
- AppDbContext: added HasCheckConstraint for Products, PurchaseOrders, PurchaseOrderItems, PurchaseReceivingItems, Sales, SaleItems, Payments.
- Migration: AddIntegrityConstraints (20261205191944).
- Applied to Supabase.

## 8. Migrations created and application status
- AddIntegrityConstraints: applied successfully to configured Supabase database.
- Rollback drops all added check constraints.

## 9. PostgreSQL verification evidence
- Migration application output: "Applying migration '20261205191944_AddIntegrityConstraints'. Done."
- No direct psql client available; constraint existence verified via successful migration and EF model.
- Manual smoke tests from prior phases remain valid.

## 10. Automated test results
- Build: 0 errors, 0 warnings.
- Tests: 118 passed, 0 failed, 0 skipped.
- No new tests added in this phase; existing regression suite covers financial/inventory flows.

## 11. Build results
- `dotnet build SCMS.sln`: 0 errors, 0 warnings.

## 12. Remaining risks and limitations
- Check constraints not exercised by InMemory tests (InMemory ignores constraints).
- No dedicated PostgreSQL integration test suite for concurrency.
- Reconciliation not automatically run on startup.
- No distributed locking for multi-instance deployment.

## 13. Explicit completion status
Phase 8.5 complete. Stop; awaiting approval before Phase 8.6.