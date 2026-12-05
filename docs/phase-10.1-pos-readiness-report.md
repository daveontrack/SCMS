# SCMS Phase 10.1 – POS Readiness Report

## Existing architecture findings
- Backend sales API supports draft sales, items, payments, complete/cancel, receipt.
- Frontend SalesPage is placeholder.
- No POS UI yet.

## Actual sales API endpoint and DTO inventory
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

## Existing frontend findings
- SalesPage placeholder.
- saleService only getSales.

## Role and authorization matrix
- Create/update/items/payments/complete: Admin, Manager, Cashier.
- Cancel: Admin, Manager.
- View/receipt: Admin, Manager, Cashier, InventoryStaff.

## POS workflow proposal
- Product search, cart, customer selection, discount, payments, checkout, receipt.

## Backend readiness assessment
- Draft cart supported.
- Item add/remove supported.
- Payments supported.
- Complete/cancel supported.
- Receipt supported.
- Discount sale-level supported.

## Missing features and required changes
- Frontend POS UI needed.
- Product search integration.
- Customer selection UI.
- Payment UI.
- Receipt printing.
- Barcode scanning frontend-only.

## UI/UX proposal
- Two-panel layout: products left, cart right; checkout modal; receipt screen.

## Testing strategy
- Frontend unit tests for cart/calculations, integration with API.

## Phased implementation roadmap
- 10.2 foundation/layout
- 10.3 product search/cart
- 10.4 customer/discount
- 10.5 payment/checkout
- 10.6 receipt/printing
- 10.7 integration/regression

## Risks and recommendations
- Backend authoritative; frontend must not calculate totals authoritatively.