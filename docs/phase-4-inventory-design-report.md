# Phase 4 – Inventory Management: Readiness Inspection & Design Report

## 1. Existing Architecture Inspection

### Solution & stack
- `backend/SCMS.sln` references `SCMS.Api` and `tests/SCMS.Tests`.
- ASP.NET Core 8, EF Core 8 + Npgsql, PostgreSQL (Supabase pending), JWT auth, RBAC.
- Layered monolith: Controllers → Services → AppDbContext. DTOs with data annotations. Consistent `/api` and `/api/v1` route aliases.

### Existing entities (6 migrations)
1. `InitialCreate` – Users (unique Username/Email, Role as string).
2. `AddFullNameToUser` – FullName on User.
3. `AddCategories` – Categories (unique Name).
4. `AddProducts` – Products (unique Sku, FK Category Restrict, indexes Name/CategoryId, numeric(18,2) prices).
5. `AddCustomers` – Customers (Phone index non-unique).
6. `AddSuppliers` – Suppliers (unique Name).

### Roles
Administrator, Manager, Cashier, InventoryStaff (single role per user, JWT claim).

### Relevant existing behavior
- Products have no stock fields yet (deliberately deferred from Phase 3).
- `AppDbContext` has no inventory DbSets.
- `Program.cs` registers auth, user, category, product, customer, supplier services.
- 61 tests passing; no inventory/sales/purchase code present.

### Concurrency/transaction patterns currently
- Services use `SaveChangesAsync` per operation; no explicit transactions or locking yet. Phase 4 will introduce transactional updates.

---

## 2. Proposed Inventory Architecture

### Design principle
Use an **auditable stock movement ledger as the source of truth**, plus a **cached balance** on `Product` for fast reads, kept consistent within the same database transaction.

- `StockMovement` rows are append-only (no deletes/updates).
- `Product.CurrentStock` (numeric(18,3)) is the cached balance, updated in the same transaction as every movement insert.
- A reconciliation check (admin-only endpoint or startup/periodic job) can recompute `SUM(direction-signed quantity)` per product and compare to `CurrentStock`, reporting drift.
- DB check constraint `CurrentStock >= 0` is the final backstop.

This balances auditability (ledger) with query performance (cached balance) for a retail workload.

---

## 3. Database Entities and Relationships

### 3.1 Product changes (Phase 4 additions)
Add to `Product`:
- `CurrentStock decimal numeric(18,3)` default 0, check `>= 0`.
- `LowStockThreshold decimal? numeric(18,3)` nullable (null = no alert).

### 3.2 StockMovement (new)
| Column | Type | Notes |
|---|---|---|
| Id | uuid PK | |
| ProductId | uuid FK→Product | Restrict |
| MovementType | varchar(30) | enum as string |
| Quantity | numeric(18,3) | > 0 (check) |
| Direction | varchar(5) | In / Out |
| ReferenceType | varchar(50) nullable | e.g. "Adjustment", "OpeningStock" |
| ReferenceId | uuid nullable | future link to Sale/Purchase |
| Reason | varchar(500) nullable | required for adjustments/corrections |
| PerformedByUserId | uuid FK→User | Restrict |
| ReversesMovementId | uuid nullable FK→StockMovement | self-ref, Restrict |
| CreatedAt | timestamptz | NOW() |

### 3.3 StockMovementType enum
`OpeningStock`, `StockIncrease`, `StockDecrease`, `StockCorrection`, `DamagedGoods`, `ExpiredGoods`, `StockReturn`, `Reversal`.

### 3.4 No separate InventoryBalance table
Balance = `Product.CurrentStock` (cached) reconciled against ledger. No separate table.

### Relationships
- Product 1..* StockMovement (Restrict).
- User 1..* StockMovement (Restrict, performed by).
- StockMovement 0..1 → StockMovement (ReversesMovementId, Restrict).

### Indexes
- `IX_StockMovements_ProductId`
- `IX_StockMovements_CreatedAt`
- `IX_StockMovements_ProductId_CreatedAt`
- `IX_StockMovements_PerformedByUserId`
- `IX_StockMovements_MovementType`
- `IX_StockMovements_ReferenceType_ReferenceId`
- `IX_Products_CurrentStock` (optional, for low-stock queries)

### Constraints
- `CK_Products_CurrentStock_NonNegative`: CurrentStock >= 0.
- `CK_StockMovements_Quantity_Positive`: Quantity > 0.
- `CK_Products_LowStockThreshold_NonNegative`: LowStockThreshold IS NULL OR >= 0.

### Deletion behavior
- Restrict on all FKs (products/users/movements are not hard-deleted; deactivation via IsActive).

---

## 4. Stock Calculation Strategy

- **Ordinary movements**: quantity > 0; Direction determines sign. New CurrentStock = CurrentStock ± Quantity.
- **Opening stock**: Direction In, type OpeningStock; sets initial balance (may be applied once per product; service guards against duplicate opening if any movement exists).
- **Correction**: compensating movement (StockCorrection) with Direction and quantity; does not edit prior rows.
- **Reversal**: creates a new movement of type Reversal with opposite direction and same quantity, referencing `ReversesMovementId`. Original movement remains immutable.
- **Reconciliation**: admin endpoint recomputes `SUM(CASE Direction WHEN 'In' THEN Quantity ELSE -Quantity END)` and compares to CurrentStock; reports drift.

---

## 5. Stock Movement Rules (enforcement)

| Rule | Enforcement |
|---|---|
| No negative stock | DB check constraint + service transaction check before commit; rollback on violation. |
| Quantity > 0 for ordinary movements | DTO `[Range]` + DB check constraint. |
| Valid product | FK constraint + service check (product exists and active for ordinary movements). |
| Responsible employee | `PerformedByUserId` from JWT claim (server-side), not from request body. |
| Reason/reference where appropriate | Required in DTO for StockCorrection/Damaged/Expired/Reversal; validated in service. |
| No silent deletion | No DELETE endpoints for movements; append-only. |
| Corrections via reversal | Reversal endpoint creates compensating movement; original untouched. |
| Transactional | All movement + balance updates wrapped in `IDbContextTransaction`; rollback on any failure. |
| numeric(18,3) quantities | `HasColumnType("numeric(18,3)")`. |
| Monetary values decimal | Already enforced (no float/double). |
| Inactive products | Service rejects ordinary new movements for inactive products; admin correction (StockCorrection) may be allowed if explicitly permitted. |
| Concurrency | Pessimistic row lock (`SELECT ... FOR UPDATE`) on Product within transaction before balance update; DB check constraint as backstop. Optimistic alternative (RowVersion) noted for future. |

---

## 6. Role and Permission Matrix (Phase 4 additions)

| Capability | Administrator | Manager | Cashier | Inventory Staff |
|---|---|---|---|---|
| View current stock | ✔ | ✔ | ✔ | ✔ |
| View movement history | ✔ | ✔ | ✖ | ✔ |
| View low-stock alerts | ✔ | ✔ | ✖ | ✔ |
| Record stock increase | ✔ | ✔ | ✖ | ✔ |
| Record stock decrease | ✔ | ✔ | ✖ | ✔ |
| Stock adjustment (correction) | ✔ | ✔ | ✖ | ✔ |
| Reversal of movement | ✔ | ✔ | ✖ | ✖ |
| Configure low-stock threshold | ✔ | ✔ | ✖ | ✖ |
| Opening stock | ✔ | ✔ | ✖ | ✔ |

Cashiers have no adjustment capability. Reversal and threshold config restricted to Admin/Manager.

---

## 7. API Endpoint Specifications (design only)

Base: `/api/v1`. Aliases `/api` preserved.

### Current stock
- `GET /api/v1/inventory/stock`
  - Roles: all authenticated.
  - Query: `productId?`, `categoryId?`, `lowStock? (bool)`, `isActive?`, `page`, `pageSize`.
  - Response: paged list of `{ productId, sku, name, categoryName, unit, currentStock, lowStockThreshold, isLowStock, isActive }`.
  - 200, 401.

- `GET /api/v1/inventory/stock/{productId}`
  - Roles: all authenticated.
  - Response: `{ productId, sku, name, unit, currentStock, lowStockThreshold, isLowStock, lastMovementAt }`.
  - 200, 404, 401.

### Movement history
- `GET /api/v1/inventory/movements`
  - Roles: Admin, Manager, Inventory Staff.
  - Query: `productId?`, `movementType?`, `direction?`, `from?`, `to?`, `performedBy?`, `page`, `pageSize`.
  - Response: paged list of movement DTOs (id, productId, productName, type, direction, quantity, reason, referenceType, referenceId, performedBy, createdAt).
  - 200, 401, 403.

- `GET /api/v1/inventory/movements/{id}`
  - Roles: Admin, Manager, Inventory Staff.
  - Response: movement DTO.
  - 200, 404, 401, 403.

### Stock adjustment / movements
- `POST /api/v1/inventory/adjustments`
  - Roles: Admin, Manager, Inventory Staff.
  - Body: `{ productId, movementType, direction (In/Out), quantity (>0), reason (required), referenceType?, referenceId? }`.
  - Validation: product exists & active (for ordinary types), quantity > 0, reason required for Correction/Damaged/Expired.
  - Response: created movement + updated currentStock.
  - 201, 400, 404, 409 (insufficient stock), 401, 403.

- `POST /api/v1/inventory/movements/{id}/reverse`
  - Roles: Admin, Manager.
  - Body: `{ reason (required) }`.
  - Creates compensating Reversal movement; original unchanged.
  - 201, 400, 404, 409 (already reversed), 401, 403.

### Low stock
- `GET /api/v1/inventory/low-stock`
  - Roles: Admin, Manager, Inventory Staff.
  - Response: paged list of products where CurrentStock <= LowStockThreshold (and threshold not null).
  - 200, 401, 403.

### Thresholds
- `PUT /api/v1/inventory/thresholds/{productId}`
  - Roles: Admin, Manager.
  - Body: `{ lowStockThreshold (>=0 or null) }`.
  - 200, 400, 404, 401, 403.

### Reconciliation (admin)
- `GET /api/v1/inventory/reconcile`
  - Roles: Administrator.
  - Response: list of products where ledger sum != CurrentStock.
  - 200, 401, 403.

---

## 8. Migration Plan

- New migration name: `AddInventoryManagement`.
- Changes:
  - Alter `Products`: add `CurrentStock numeric(18,3) NOT NULL DEFAULT 0`, `LowStockThreshold numeric(18,3) NULL`, check constraints.
  - Create `StockMovements` table with columns/constraints/indexes/FKs above.
- Preserve all six existing migrations (no edits/deletes).
- No drops/resets of existing tables.
- Apply only after Supabase connection verified and approved.

---

## 9. Testing Plan

### Unit tests
- Movement type validation.
- Quantity validation (>0).
- Direction sign logic.
- Reconciliation computation.

### Integration tests (InMemory DB)
- Opening stock creates movement + updates balance.
- Stock increase/decrease updates balance and creates movement.
- Insufficient stock → 409, no partial changes (transaction rollback).
- Zero/negative quantity → 400.
- Invalid product id → 404.
- Inactive product → 409 (for ordinary types).
- Unauthorized (no token) → 401.
- Cashier cannot adjust → 403.
- Inventory Staff cannot reverse → 403.
- Movement history pagination/filtering.
- Reversal creates compensating movement; original unchanged; double reversal → 409.
- Low-stock listing.
- Threshold update validation (negative rejected).
- Concurrency: two parallel decreases of last unit → one succeeds, one 409 (test with InMemory may not fully exercise row locks; note limitation).

### PostgreSQL-specific tests (when Supabase/local PG available)
- Check constraints (negative stock rejected at DB).
- `FOR UPDATE` locking behavior.
- Migration application and schema inspection.

---

## 10. Security Considerations

- `PerformedByUserId` taken from JWT claim, never request body.
- All endpoints require authentication; roles enforced server-side.
- Input validation via DTOs + service checks; no raw SQL concatenation.
- Movement rows append-only; no delete endpoints.
- Audit trail: actor, action, entity, timestamp (AuditLog integration deferred to Phase 6, but movement table itself captures actor/timestamp).
- Secrets not exposed; health endpoint unchanged.

---

## 11. Risks and Design Decisions

1. **Cached balance consistency**: mitigated by single transaction + row lock + check constraint + reconciliation endpoint.
2. **Concurrency**: pessimistic `FOR UPDATE` chosen for correctness; may limit throughput under heavy load; optimistic alternative deferred.
3. **Opening stock duplication**: service guards (no movements exist) but race condition possible; mitigated by transaction + unique partial index on (ProductId) where MovementType='OpeningStock' (optional, proposed).
4. **Reversal of already-reversed movement**: service checks `ReversesMovementId` uniqueness (partial unique index) to prevent double reversal.
5. **Inactive products**: ordinary movements blocked; admin correction allowed via StockCorrection (documented exception).
6. **Precision**: quantities numeric(18,3); monetary remain numeric(18,2).
7. **Remote DB pending**: Supabase not configured; migration not applied.

---

## 12. Recommended Implementation Sequence (Phase 4.2+)

1. 4.2: Add Product.CurrentStock + LowStockThreshold, create StockMovement entity, EF config, migration `AddInventoryManagement`. Update AppDbContext + Program.cs (no service yet).
2. 4.3: Implement IInventoryService/InventoryService (adjustments, reversal, queries, reconciliation) with transactions + locking.
3. 4.4: Implement InventoryController with endpoints above.
4. 4.5: Add integration tests; run full suite.
5. 4.6: Update docs (05, 06, 07, 08, 09) and phase report.

Do not begin implementation until this design is approved.
## Implementation Status

Phase 4.2 implemented. Migration `AddInventoryManagement` generated. 79 tests passing (61 prior + 18 inventory). PostgreSQL-specific concurrency/locking tests not executed (InMemory provider used); row locking remains unverified.
