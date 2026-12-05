# 07 – Database Design Overview

## 1. Purpose

This document describes the PostgreSQL database entities, relationships, and constraints at a conceptual/logical level. No migrations or DDL are implemented in Phase 1.

## 2. Database

- Engine: PostgreSQL (hosted on Supabase).
- Access: EF Core with Npgsql provider.
- Currency values: `decimal`/`numeric` with appropriate precision (e.g., `numeric(18,2)`).

## 3. Core Entities

### 3.1 User
- Id (PK), Username (unique), Email (unique, optional), PasswordHash, Role, IsActive, CreatedAt, UpdatedAt.

### 3.2 Category
- Id (PK), Name (unique within scope), Description, IsActive, CreatedAt.

### 3.3 Product
- Id (PK), Sku (unique), Name, CategoryId (FK→Category), Unit, CostPrice (decimal), SellingPrice (decimal), CurrentStock (decimal/numeric, >=0), IsActive, CreatedAt, UpdatedAt.

### 3.4 Customer
- Id (PK), Name, Phone, Address (optional), Notes (optional), IsActive, CreatedAt, UpdatedAt.

### 3.5 Sale
- Id (PK), CustomerId (FK→Customer, nullable), Status (Draft/Completed/Cancelled), TotalAmount (decimal), CreatedByUserId (FK→User), CreatedAt, CompletedAt (nullable), CancelledAt (nullable), CancellationReason (nullable).

### 3.6 SaleItem
- Id (PK), SaleId (FK→Sale), ProductId (FK→Product), Quantity (decimal >0), UnitPrice (decimal), LineTotal (decimal).

### 3.7 Payment
- Id (PK), SaleId (FK→Sale), Method (Cash/BankTransfer/Telebirr/Chapa), Amount (decimal), Status (Pending/Completed/Failed), Reference (nullable), PaidAt, RecordedByUserId (FK→User).

### 3.8 Purchase
- Id (PK), SupplierName, PurchaseDate, Status (Draft/Received/Cancelled), TotalCost (decimal), ReceivedByUserId (FK→User, nullable), CreatedByUserId (FK→User), CreatedAt, ReceivedAt (nullable).

### 3.9 PurchaseItem
- Id (PK), PurchaseId (FK→Purchase), ProductId (FK→Product), Quantity (decimal >0), UnitCost (decimal), LineTotal (decimal).

### 3.10 StockMovement
- Id (PK), ProductId (FK→Product), MovementType (Sale/Purchase/Adjustment/Reversal), Quantity (decimal, signed or with direction), Direction (In/Out), ReferenceType, ReferenceId, PerformedByUserId (FK→User), CreatedAt, Notes (optional).

### 3.11 AuditLog
- Id (PK), ActorUserId (FK→User), Action, EntityType, EntityId, Details (JSON/text), CreatedAt.

## 4. Relationships

- Category 1..* Product
- Product 1..* SaleItem, PurchaseItem, StockMovement
- Customer 0..* Sale
- Sale 1..* SaleItem
- Sale 1..* Payment
- Purchase 1..* PurchaseItem
- User 1..* Sale (created by), Payment (recorded by), Purchase, StockMovement, AuditLog

## 5. Constraints

- Unique: User.Username, User.Email, Product.Sku, Category.Name (within scope).
- FKs with appropriate cascade rules (prefer Restrict/NoAction for financial history).
- Check constraints: Product.CurrentStock >= 0; SaleItem.Quantity > 0; PurchaseItem.Quantity > 0; amounts >= 0.
- Non-null for required fields.

## 6. Transaction Integrity

- Sale completion must be a single DB transaction: update Sale status, insert/update payments validation, decrease stock, insert stock movements.
- Purchase receiving: update Purchase status, increase stock, insert stock movements.
- Sale cancellation: set status Cancelled, create reversal stock movements, restore stock.
- Stock adjustments: update stock + insert movement.
- On any failure, rollback entire transaction.

## 7. Concurrency

- Use DB-level constraints and transactional updates to prevent negative stock.
- Consider row-level locking/optimistic concurrency (RowVersion) for Product stock updates (future).

## 8. Auditability

- No hard delete of completed financial records (Sale, Payment, Purchase, StockMovement).
- Cancellation uses status change + reversal records.
- AuditLog captures actor/action/entity/timestamp.

## 9. Future Schema Planning

- Add indexes on frequently queried columns (Sku, Product.Name, Sale.CreatedAt, Payment.Method).
- Add RowVersion for concurrency.
- Add tables for Suppliers (if normalized), Tax/VAT, Discounts (future).
- Add refresh tokens table if needed.
- Keep migrations in `database/` directory (future).

## 10. Assumptions

- Single currency (ETB) → no currency column initially (could add later).
- No multi-branch → no BranchId initially (could add later).
- Telebirr/Chapa recorded manually first.

## 11. Inventory Management (Phase 4.2)

### Product (extended)
- `CurrentStock` decimal(18,3), NOT NULL, default 0, CHECK >= 0.
- `LowStockThreshold` decimal(18,3), nullable, CHECK >= 0 if not null.

### StockMovement (new)
- `Id` uuid PK
- `ProductId` uuid FK → Products (Restrict)
- `MovementType` varchar(30) NOT NULL
- `QuantityChange` numeric(18,3) NOT NULL, CHECK <> 0
- `ReferenceType` varchar(50), `ReferenceId` uuid
- `Reason` varchar(500), `Notes` varchar(1000)
- `PerformedByUserId` uuid FK → Users (Restrict)
- `ReversesMovementId` uuid FK → StockMovements (Restrict), unique filtered index
- `CreatedAt` timestamptz, default NOW()
- Indexes: ProductId, CreatedAt, (ProductId, CreatedAt), PerformedByUserId, MovementType, (ReferenceType, ReferenceId).

### Movement types
OpeningStock, StockIncrease, StockDecrease, StockCorrection, DamagedGoods, ExpiredGoods, StockReturn, Reversal.

### Consistency
- Ledger is source of truth; `Product.CurrentStock` cached projection updated in same transaction.
- Negative stock prevented by service check and DB CHECK constraint.
- Reversal uses compensating movement; original never modified; reversal cannot be reversed; duplicate reversal prevented by unique filtered index.
