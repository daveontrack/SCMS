# SCMS Phase 9.8.2 – Loyalty & Discounts Backend Report

## Files created and modified
- Models, DTOs, services, controllers, migration AddLoyaltyDiscounts.

## Database entities and migrations
- LoyaltyAccount, LoyaltyTransaction, Discount, Sale.DiscountId.

## Loyalty rules and formulas
- 1 point per 10 ETB of discounted subtotal, rounded down.

## Discount calculations
- Percentage/fixed, max discount, validity dates.

## SaleService integration
- Discount applied at completion; loyalty earn/reverse integrated.

## API endpoints and DTOs
- GET /api/v1/customers/{id}/loyalty
- GET /api/v1/customers/{id}/loyalty/transactions
- GET/POST/PUT /api/v1/discounts

## Authorization
- Per matrix.

## Audit logging
- Discount create/update, loyalty earn/reverse.

## Test results
- Backend tests: 118 passed.

## Supabase verification
- Discount 10% => 2.0 on 20, total 18.0.
- Loyalty balance 1 point.

## Build results
- 0 errors.

## Unresolved business decisions
- Redemption conversion (points to ETB) not specified; redemption not implemented.

## Remaining limitations
- No redemption until conversion defined; no item-level discounts.