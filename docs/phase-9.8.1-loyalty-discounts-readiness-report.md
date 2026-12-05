# SCMS Phase 9.8.1 – Loyalty & Discounts Readiness Report

## Existing architecture findings
- Sale already has DiscountAmount and TotalAmount; SaleItem has DiscountAmount and LineTotal.
- Customer entity has no loyalty account.
- No discount/loyalty entities exist.
- AuditService exists.

## Loyalty business rules
- Proposed: 1 point per 10 ETB of eligible completed sale subtotal (after discount).
- Points ledger (LoyaltyTransaction) is source of truth; LoyaltyAccount caches balance.
- Reversal on cancellation.

## Discount business rules
- Percentage and fixed discounts.
- Sale-level and item-level discounts.
- Start/expiry, active flag, max limit.
- Prevent stacking and expired usage.

## Proposed database entities
- LoyaltyAccount (CustomerId, PointsBalance, CreatedAt, UpdatedAt)
- LoyaltyTransaction (Id, AccountId, SaleId?, Type, Points, CreatedAt, CreatedByUserId)
- Discount (Id, Name, Type, Value, Scope, StartDate, EndDate, IsActive, MaxDiscount, CreatedByUserId)

## Proposed API contracts
- GET /api/v1/customers/{id}/loyalty
- GET /api/v1/customers/{id}/loyalty/transactions
- POST /api/v1/loyalty/redeem
- GET/POST/PUT /api/v1/discounts
- Apply discount during sale checkout (extend SaleService)

## Authorization matrix
- View loyalty: Admin, Manager, Cashier.
- Redeem: Admin, Manager, Cashier.
- Create/edit discounts: Admin, Manager.
- Apply discounts: Admin, Manager, Cashier.

## POS integration plan
- Extend sale create/update to accept discountId and pointsRedemption.

## Financial integrity risks
- Need transactional consistency; use DB transactions.
- Points calculation on discounted subtotal.

## Migration impact
- New tables LoyaltyAccounts, LoyaltyTransactions, Discounts.
- Additive only.

## Testing strategy
- Unit/integration for points, discounts, cancellation reversal, concurrency.

## Unresolved questions
- Points expiration? Not in this phase.
- Multi-discount stacking policy.

## Recommended implementation sequence
- Phase 9.8.2 backend, 9.8.3 frontend, 9.8.4 verification.