# SCMS Phase 9.6.2 – Inventory Frontend Report

## Successful reversal
- First reversal: 201 Created, movementType 7, quantityChange -2.
- Duplicate reversal: 409 "This movement has already been reversed."
- Stock restored to 3.0.
- Reconciliation status OK, difference 0.

## Test coverage
- InventoryPage.test.jsx: 2 tests (stock list, cashier hiding).
- Full suite: 11 files, 18 passed.
- Build succeeded.

## Supabase integrity
- Ledger balance equals cached balance.
- No negative stock. Test adjustment/reversal recorded as audit history.

## Remaining limitations
- Inventory value not displayed (no endpoint).