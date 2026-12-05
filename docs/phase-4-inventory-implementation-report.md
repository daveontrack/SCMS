# Phase 4.2 Inventory Management Implementation Report

## Entities and Relationships
- `Product` extended with `CurrentStock` (numeric 18,3) and `LowStockThreshold` (numeric 18,3, nullable).
- `StockMovement` (new): Id, ProductId, MovementType, QuantityChange (signed), ReferenceType/ReferenceId, Reason, Notes, PerformedByUserId, ReversesMovementId, CreatedAt.
- FKs: Product (Restrict), PerformedByUser (Restrict), ReversesMovement (Restrict).
- Unique filtered index on `ReversesMovementId` prevents duplicate reversal. CHECK constraints: QuantityChange <> 0, Product.CurrentStock >= 0, Product.LowStockThreshold >= 0 (if not null).

## Inventory Calculation Logic
- `QuantityChange` is signed: positive increases stock, negative decreases.
- New balance = CurrentStock + QuantityChange; rejected if negative.
- `Product.CurrentStock` updated in same transaction as movement insert.
- Reversal creates compensating movement with opposite quantity; original immutable.

## Movement Types
OpeningStock, StockIncrease, StockDecrease, StockCorrection, DamagedGoods, ExpiredGoods, StockReturn, Reversal.

## API Endpoints
See docs/09-api-design-overview.md. Base `/api/v1/inventory`.

## Authorization
See docs/05-user-roles-permissions.md.

## Migration
`AddInventoryManagement` (preserves all 6 prior migrations). Alters Products, creates StockMovements with indexes and constraints. Not applied to Supabase (no connection configured).

## Tests
- `InventoryIntegrationTests.cs`: 18 tests covering opening/increase/decrease/insufficient/zero/negative/invalid product/inactive/unauthorized/history/reversal/duplicate reversal/reversal-of-reversal/low-stock/reconciliation/transaction rollback/permission checks.
- Total tests: 79 passed, 0 failed.

## PostgreSQL Verification Status
- InMemory provider used in tests; transactions ignored (configured to suppress warning).
- `SELECT ... FOR UPDATE` row locking not exercised; concurrency behavior unverified.
- CHECK constraints and unique filtered index not verified against PostgreSQL.
- These remain unverified until a PostgreSQL instance is available.

## Known Limitations
- Reconciliation is read-only.
- No multi-branch support.
- No sales/purchases integration.
- PerformedBy derived from JWT claims only.
- InMemory tests do not prove PostgreSQL concurrency.
EOF