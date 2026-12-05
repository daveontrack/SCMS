# SCMS Phase 10.5 – POS Payments & Checkout Report

## Idempotency design
- Payment.IdempotencyKey (nullable, max 100).
- Unique index on (SaleId, IdempotencyKey) where not null.
- AddPayment checks existing key and returns original if payload matches; rejects different payload (409).
- Concurrency handled via DbUpdateException.
- Frontend generates crypto.randomUUID() per payment attempt and reuses until success.

## Supabase verification
- Same key + same payload: p1/p2 same id, count 1.
- Same key + different payload: 409.
- Split payment with new key: 200, count 2.

## Authorization
- Admin/Manager/Cashier: payment 200, complete 200.
- InventoryStaff: sale create 403.
- Unauthenticated: 401.

## Tests/build
- Backend: 118 passed.
- Frontend build succeeded.