# SCMS Phase 9.8.3 – Loyalty & Discounts Frontend Report

## Files created and modified
- frontend/src/services/loyaltyService.js
- frontend/src/services/discountService.js
- frontend/src/pages/CustomersPage.jsx (loyalty summary + transactions)
- frontend/src/pages/DiscountsPage.jsx
- frontend/src/app/router.jsx
- frontend/src/utils/roles.js
- frontend/src/test/DiscountsPage.test.jsx

## Pages and components
- Discount Management page.
- Loyalty summary and transactions in customer details.

## API endpoints used
- GET /api/v1/customers/{id}/loyalty
- GET /api/v1/customers/{id}/loyalty/transactions
- GET/POST/PUT /api/v1/discounts

## Loyalty UI behavior
- Shows balance, total earned, total redeemed, and transaction history.

## Discount management behavior
- List, create, edit discounts (Sale scope only).

## Authorization
- Discount view: Admin/Manager/Cashier.
- Discount create/edit: Admin/Manager.
- InventoryStaff denied.

## POS integration
- Deferred: SalesPage is placeholder.

## Tests and build
- Frontend tests: 16 passed.
- Build: succeeded.

## Known limitations
- No redemption UI (backend blocked).
- No POS discount selector (no POS UI).
- Product/Category discount scopes not supported by backend.
- No item-level discounts.