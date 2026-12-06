# SCMS Normalization Analysis

## 1. First Normal Form (1NF)

- Each table has a primary key.
- All attributes are atomic (no repeating groups or multi-valued columns).
- No arrays or lists are stored in a single column; line items are separate tables (`SaleItems`, `PurchaseOrderItems`, `PurchaseReceivingItems`).
- Therefore the schema satisfies 1NF.

## 2. Second Normal Form (2NF)

- All tables have a single-column primary key (UUID), so there are no partial dependencies on a composite key.
- Non-key attributes depend on the whole primary key.
- Therefore the schema satisfies 2NF.

## 3. Third Normal Form (3NF)

- Non-key attributes depend only on the primary key, not on other non-key attributes.
- Foreign keys reference independent entities; descriptive attributes are stored in their owning tables (e.g., product name in `Products`, not repeated in `SaleItems` except as snapshots).
- No transitive dependencies are present in the normalized entities.
- Therefore the schema is in at least 3NF.

## 4. Intentional Denormalization / Cached Values

- `Product.CurrentStock` is a cached projection of the `StockMovements` ledger. It is updated in the same transaction as movement insertion to avoid recomputing the sum on every read. This is intentional for performance and is kept consistent transactionally.
- `SaleItems` stores `ProductNameSnapshot`, `Sku`, and `Unit` to preserve historical sale details even if product master data changes later.
- `SaleItems.UnitCostSnapshot` preserves cost at sale time for margin reporting.
- `PurchaseReceivingItems.UnitCostSnapshot` preserves cost at receiving time.
- `AuditLogs.Username` stores a username snapshot so audit history remains readable if the user is deleted (FK set null).
- These denormalizations are deliberate for auditability and performance and are maintained consistently by the application.

## 5. Many-to-Many Relationships

- Many-to-many relationships are resolved with associative/line-item tables:
  - `Sale` ↔ `Product` via `SaleItems`
  - `PurchaseOrder` ↔ `Product` via `PurchaseOrderItems`
  - `PurchaseReceiving` ↔ `PurchaseOrderItem` via `PurchaseReceivingItems`
  - `LoyaltyAccount` ↔ `Sale` via `LoyaltyTransactions`
- No direct many-to-many tables without a junction entity exist.