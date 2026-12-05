# SCMS Phase 10.4 – POS Customer & Discount Report

## Files created and modified
- frontend/src/services/saleService.js
- frontend/src/pages/SalesPage.jsx

## API endpoints used
- GET /api/v1/customers
- GET /api/v1/discounts
- PUT /api/v1/sales/{id}

## Behavior
- Customer search and selection.
- Walk-in via null customerId.
- Discount selection via discountId.
- Backend-calculated totals.

## Tests/build
- Frontend tests: 10 files, 16 passed.
- Build: succeeded.

## Known limitations
- No payments/checkout/receipt yet.