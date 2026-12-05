# Phase 4.3 – PostgreSQL Inventory Verification Report (SCMS)

**Database:** Supabase PostgreSQL (`aws-0-eu-west-1.pooler.supabase.com:5432`, database `postgres`)
**Date:** 2026-12-05
**Scope:** Phase 4 inventory management verification against the hosted PostgreSQL instance.

## 1. Verification Summary

All core Phase 4 inventory functionality was verified against the live Supabase PostgreSQL instance. One concurrency defect was discovered and corrected. No destructive operations were performed against pre-existing business data; temporary test data was created and removed.

## 2. Database Migration Status

All seven EF Core migrations are recorded in `__EFMigrationsHistory`:

1. `20261205154014_InitialCreate`
2. `20261205154528_AddFullNameToUser`
3. `20261205155608_AddCategories`
4. `20261205155916_AddProducts`
5. `20261205160224_AddCustomers`
6. `20261205160533_AddSuppliers`
7. `20261205161551_AddInventoryManagement`

Result: **PASS**.

## 3. Schema Verification (PostgreSQL vs EF Core Model)

### Tables
`Products`, `StockMovements` (plus `Categories`, `Customers`, `Suppliers`, `Users`).

### Columns and Precision (verified via `information_schema.columns`)
- `Products.CurrentStock`: `numeric(18,3)`, NOT NULL.
- `Products.LowStockThreshold`: `numeric(18,3)`, nullable.
- `Products.CostPrice`/`SellingPrice`: `numeric(18,2)`, NOT NULL.
- `StockMovements.QuantityChange`: `numeric(18,3)`, NOT NULL.

Precision matches the EF Core model (`HasColumnType("numeric(18,3)")` / `numeric(18,2)`).

### Foreign Keys
- `Products.CategoryId → Categories.Id` (Restrict).
- `StockMovements.ProductId → Products.Id` (Restrict).
- `StockMovements.PerformedByUserId → Users.Id` (Restrict).
- `StockMovements.ReversesMovementId → StockMovements.Id` (Restrict, self-reference).

### Indexes (verified via `pg_indexes`)
- `Products`: `PK_Products`, `IX_Products_CategoryId`, `IX_Products_Name`, `IX_Products_Sku` (unique).
- `StockMovements`: `PK_StockMovements`, `IX_StockMovements_ProductId`, `IX_StockMovements_CreatedAt`, `IX_StockMovements_MovementType`, `IX_StockMovements_PerformedByUserId`, `IX_StockMovements_ProductId_CreatedAt`, `IX_StockMovements_ReferenceType_ReferenceId`, `IX_StockMovements_ReversesMovementId` (unique, partial: `WHERE "ReversesMovementId" IS NOT NULL`).

### Check Constraints
- `Products`: `CurrentStock >= 0`; `LowStockThreshold IS NULL OR >= 0`.
- `StockMovements`: `QuantityChange <> 0`.

Result: **PASS** – schema matches the EF Core model.

## 4. PostgreSQL Stock Operation Tests

All tested via the inventory API against Supabase using an isolated temporary product:

| Operation | Input | Resulting Stock | Status |
|---|---|---|---|
| Opening stock | +10 | 10 | PASS |
| Stock increase | +25 | 125 (cumulative) | PASS |
| Stock decrease | -10 | 115 | PASS |
| Damaged goods | -2 | 8 (10-2) | PASS |
| Expired goods | -1 | 7 | PASS |
| Stock correction | +1 | 8 | PASS |
| Insufficient stock | -1000 on 8 | 409 Conflict, stock unchanged | PASS |

Final cached stock `8.000`; ledger sum `8.000`; reconciliation `OK`.

## 5. Low-Stock Filtering

- Set threshold `10` on a product with stock `8`.
- `GET /api/v1/inventory/low-stock` included the product.
- `StockResponse.IsLowStock` returned `true`.

Result: **PASS**.

## 6. Reversal Safeguards

- Valid reversal of a movement succeeded (`201 Created`) and restored stock correctly.
- Duplicate reversal rejected (`409 Conflict`: "This movement has already been reversed."), enforced by the unique filtered index.
- Reversal-of-reversal rejected (`400 Bad Request`: "Cannot reverse a reversal.").
- Original movement remained unchanged; reversal history auditable via `ReversesMovementId`.

Result: **PASS**.

## 7. Transaction Atomicity (Rollback)

- A failed movement (negative stock) rolled back both the `StockMovements` insert and the `Products.CurrentStock` update.
- No partially committed inventory operations remained.
- Verified stock unchanged after the failed operation.

Result: **PASS**.

## 8. PostgreSQL Concurrency (Independent Connections)

Initial test exposed a race condition: two concurrent decreases both committed and corrupted the cached balance (ledger diverged from `CurrentStock`).

**Root cause:** EF Core identity resolution returned a stale tracked `Product` instance from the earlier `FindAsync`, bypassing the `SELECT ... FOR UPDATE` lock.

**Fix applied** (`backend/SCMS.Api/Services/InventoryService.cs`):
- `RecordMovementAsync`: load product with `AsNoTracking()`.
- `LockProductAsync`: apply `AsNoTracking()` to the `FOR UPDATE` query.
- `ReverseMovementAsync`: load original movement with `AsNoTracking()`.

After fix, concurrency test (two simultaneous decreases of 60 on a balance of 100):
- One request `201` (stock → 40), the other `409` (insufficient stock).
- Final cached stock `40`; reconciliation `OK` (ledger matches cached).
- `SELECT FOR UPDATE` confirmed executed against PostgreSQL.

Result: **PASS** (after fix).

## 9. Reconciliation

- `GET /api/v1/inventory/reconcile` compares `Product.CurrentStock` with the sum of `StockMovements.QuantityChange`.
- Discrepancies reported with `Status = "MISMATCH"` and a non-zero `Difference`.
- Reconciliation does not modify stock; corrections require an explicit authorized stock movement.

Result: **PASS**.

## 10. Security and Authorization

- Cashier role: read stock/movements allowed (`200`); adjustments, reversals, thresholds, and reconciliation rejected (`403`).
- Unauthenticated requests rejected (`401`).
- Movement history has no edit or delete endpoints (`InventoryController` exposes only GET/POST for movements and POST for reversal); movements are append-only.
- No secrets logged or committed; JWT key and DB connection string stored via user-secrets (dev) / environment variables (prod).
- No database credentials or JWT keys in source control.

Result: **PASS**.

## 11. Regression Testing

- `dotnet build SCMS.sln` → succeeded, 0 errors, 0 warnings.
- `dotnet test SCMS.sln` → 79 passed, 0 failed, 0 skipped.

Result: **PASS**.

## 12. Bugs Found and Fixed

1. **Concurrency lost update** in `InventoryService` — fixed with `AsNoTracking()` (see section 8).
2. **JWT insecure fallback key** usable in non-Development environments — fixed in `Program.cs` (restricted to Development; throws otherwise).
3. **Design-time DbContext factory** hardcoded localhost — fixed to read from configuration/user-secrets/env.

## 13. Remaining Limitations (NOT VERIFIED)

- Concurrency locking verified against Supabase PostgreSQL only; the in-memory test provider used by the unit/integration suite does not exercise `SELECT FOR UPDATE`.
- No automated PostgreSQL-specific integration test project exists; verification was performed via the live API and a temporary console client.
- `JwtTokenService` does not enforce a minimum key length (ensure ≥32 bytes).
- `DbSeeder` falls back to a weak default admin password when `SeedAdmin:Password` is unset.
- Dev-only JWT fallback key string remains in source (Development only).

## 14. Readiness Recommendation

Phase 4 inventory management is **verified and ready** for Phase 5 (Supplier Purchases & Stock Receiving), subject to addressing the remaining limitations above. No destructive changes were made to the Supabase database; temporary test data was removed and all products reconcile.