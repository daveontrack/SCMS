# SCMS Phase 10.3 – POS Product Search & Shopping Cart Report

## Files created and modified
- frontend/src/services/saleService.js
- frontend/src/pages/SalesPage.jsx

## API endpoints used
- GET /api/v1/products
- POST /api/v1/sales
- POST /api/v1/sales/{id}/items
- DELETE /api/v1/sales/{id}/items/{itemId}

## Behavior
- Product search by name/SKU.
- Cart with quantity controls and stock validation.
- Draft sale created on first add.

## Tests/build
- Frontend tests: 10 files, 16 passed.
- Build: succeeded.

## Known limitations
- No update item quantity endpoint; handled by remove+add.
- Draft persistence across refresh not supported.
- No customer/discount/payment/checkout/receipt yet.