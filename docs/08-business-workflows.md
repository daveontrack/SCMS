# 08 – Business Workflows

## 1. Sale Workflow (Happy Path)

1. Cashier logs in.
2. Cashier starts a new sale (Draft).
3. Cashier optionally selects a customer.
4. Cashier adds products and quantities; system checks stock availability.
5. System calculates line totals and sale total (decimal).
6. Cashier applies payment(s) (method + amount).
7. Cashier completes sale:
   - Validate payment total >= sale total.
   - Validate stock sufficient for all items.
   - Transaction: set status Completed, decrease stock, create StockMovement (Out) per item, finalize payments.
8. System shows receipt/summary.

## 2. Sale Cancellation Workflow

1. Manager/Administrator selects a completed sale.
2. Provides cancellation reason.
3. Transaction: set status Cancelled, create reversal StockMovement (In) per item restoring stock, mark payments as refunded/reversed (status update), create AuditLog.
4. Original sale record remains (not deleted).

## 3. Purchase / Receiving Workflow

1. Manager/Inventory Staff creates purchase record with supplier and items.
2. Status Draft/Ordered.
3. On receiving goods, set status Received:
   - Transaction: increase stock per item, create StockMovement (In), set ReceivedAt and ReceivedBy.
4. Purchase history retained.

## 4. Inventory Adjustment Workflow

1. Inventory Staff/Administrator selects product and enters adjustment quantity (+/-) and reason.
2. System validates resulting stock >= 0.
3. Transaction: update stock, create StockMovement (Adjustment).
4. Audit log entry.

## 5. Stock Movement Recording

Every stock change creates a StockMovement with: product, quantity, direction, type, reference, employee, timestamp, notes.

## 6. User Management Workflow

1. Administrator creates employee account (username, role, temporary password).
2. Employee logs in and changes password.
3. Administrator can deactivate/reactivate accounts.

## 7. Payment Workflow

1. During sale, Cashier selects payment method and amount.
2. For non-cash (Bank Transfer/Telebirr/Chapa), optionally record reference/transaction id.
3. Payment status tracked (Pending/Completed/Failed).
4. Sale completion requires payment total >= sale total.

## 8. Product Management Workflow

1. Inventory Staff/Manager creates category (if needed).
2. Create product with SKU, prices, initial stock.
3. Update details/prices as needed.
4. Deactivate product when discontinued (no new sales; history retained).

## 9. Customer Management Workflow

1. Cashier/Manager creates customer at checkout or in management screen.
2. View customer purchase history.

## 10. Reporting Workflow

1. Manager/Administrator selects report type and date range.
2. System aggregates completed sales/payments/stock.
3. Display/export summary.

## 11. Error/Edge Cases

- Insufficient stock at completion → reject, no changes.
- Payment insufficient → reject completion.
- Concurrent sale of last item → one succeeds, other rejected (constraint/transaction).
- Deactivated product → cannot be added to sale.
- Deactivated user → cannot log in.

## Inventory Management Workflow (Phase 4.2)

1. Opening stock recorded once per product.
2. Stock increases/decreases recorded as signed movements.
3. Adjustments (correction/damaged/expired/return) require reason.
4. Reversal creates compensating movement; original immutable.
5. Cached `Product.CurrentStock` updated in same transaction as movement.
6. Low-stock products identified by threshold comparison.
7. Reconciliation compares ledger sum vs cached balance (read-only).
