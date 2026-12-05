# SCMS Database Schema

All types are PostgreSQL types. Column nullability and defaults are based on EF Core configuration and migrations.

## Users
- Id: uuid, PK, not null
- FullName: varchar(100), not null
- Username: varchar(50), not null, unique
- Email: varchar(200), null
- PasswordHash: text, not null
- Role: varchar (enum as string), not null
- IsActive: boolean, not null, default true
- CreatedAt: timestamptz, not null, default NOW()
- UpdatedAt: timestamptz, not null, default NOW()
- TokenVersion: integer, not null, default 0

## Categories
- Id: uuid, PK, not null
- Name: varchar(100), not null, unique
- Description: varchar(500), null
- IsActive: boolean, not null, default true
- CreatedAt: timestamptz, not null, default NOW()
- UpdatedAt: timestamptz, not null, default NOW()

## Products
- Id: uuid, PK, not null
- Sku: varchar(50), not null, unique
- Name: varchar(200), not null
- CategoryId: uuid, not null, FK -> Categories.Id (Restrict)
- Unit: varchar(20), not null
- CostPrice: numeric(18,2), not null
- SellingPrice: numeric(18,2), not null
- CurrentStock: numeric(18,3), not null, default 0
- LowStockThreshold: numeric(18,3), null
- IsActive: boolean, not null, default true
- CreatedAt: timestamptz, not null, default NOW()
- UpdatedAt: timestamptz, not null, default NOW()

## Customers
- Id: uuid, PK, not null
- Name: varchar(200), not null
- Phone: varchar(30), null
- Address: varchar(500), null
- Notes: varchar(1000), null
- IsActive: boolean, not null, default true
- CreatedAt: timestamptz, not null, default NOW()
- UpdatedAt: timestamptz, not null, default NOW()

## Suppliers
- Id: uuid, PK, not null
- Name: varchar(200), not null, unique
- ContactPerson: varchar(100), null
- Phone: varchar(30), null
- Email: varchar(200), null
- Address: varchar(500), null
- Notes: varchar(1000), null
- IsActive: boolean, not null, default true
- CreatedAt: timestamptz, not null, default NOW()
- UpdatedAt: timestamptz, not null, default NOW()

## StockMovements
- Id: uuid, PK, not null
- ProductId: uuid, not null, FK -> Products.Id (Restrict)
- MovementType: varchar(30), not null
- QuantityChange: numeric(18,3), not null
- ReferenceType: varchar(50), null
- ReferenceId: uuid, null
- Reason: varchar(500), null
- Notes: varchar(1000), null
- PerformedByUserId: uuid, not null, FK -> Users.Id (Restrict)
- ReversesMovementId: uuid, null, FK -> StockMovements.Id (Restrict), unique (filtered)
- CreatedAt: timestamptz, not null, default NOW()

## PurchaseOrders
- Id: uuid, PK, not null
- PurchaseNumber: varchar(50), not null, unique
- SupplierId: uuid, not null, FK -> Suppliers.Id (Restrict)
- Status: varchar(30), not null
- PurchaseDate: timestamptz, not null
- ExpectedDeliveryDate: timestamptz, null
- SupplierInvoiceNumber: varchar(100), null
- Reference: varchar(100), null
- Notes: varchar(1000), null
- Subtotal: numeric(18,2), not null
- DiscountAmount: numeric(18,2), not null
- TotalAmount: numeric(18,2), not null
- CreatedByUserId: uuid, not null, FK -> Users.Id (Restrict)
- CreatedAt: timestamptz, not null, default NOW()
- UpdatedAt: timestamptz, not null, default NOW()

## PurchaseOrderItems
- Id: uuid, PK, not null
- PurchaseOrderId: uuid, not null, FK -> PurchaseOrders.Id (Cascade)
- ProductId: uuid, not null, FK -> Products.Id (Restrict)
- OrderedQuantity: numeric(18,3), not null
- ReceivedQuantity: numeric(18,3), not null, default 0
- UnitCost: numeric(18,2), not null
- LineTotal: numeric(18,2), not null
- CreatedAt: timestamptz, not null, default NOW()
- UpdatedAt: timestamptz, not null, default NOW()

## PurchaseReceivings
- Id: uuid, PK, not null
- ReceivingNumber: varchar(50), not null, unique
- PurchaseId: uuid, not null, FK -> PurchaseOrders.Id (Cascade)
- ReceivedAt: timestamptz, not null
- SupplierDeliveryReference: varchar(100), null
- Notes: varchar(1000), null
- ReceivedByUserId: uuid, not null, FK -> Users.Id (Restrict)
- CreatedAt: timestamptz, not null, default NOW()

## PurchaseReceivingItems
- Id: uuid, PK, not null
- PurchaseReceivingId: uuid, not null, FK -> PurchaseReceivings.Id (Cascade)
- PurchaseItemId: uuid, not null, FK -> PurchaseOrderItems.Id (Restrict)
- QuantityReceived: numeric(18,3), not null
- UnitCostSnapshot: numeric(18,2), not null
- InventoryMovementId: uuid, null
- CreatedAt: timestamptz, not null, default NOW()

## Sales
- Id: uuid, PK, not null
- SaleNumber: varchar(50), not null, unique
- CustomerId: uuid, null, FK -> Customers.Id (Restrict)
- Status: varchar(20), not null
- Subtotal: numeric(18,2), not null
- DiscountAmount: numeric(18,2), not null
- TaxAmount: numeric(18,2), not null
- TotalAmount: numeric(18,2), not null
- PaidAmount: numeric(18,2), not null
- ChangeAmount: numeric(18,2), not null
- Notes: varchar(1000), null
- SoldByUserId: uuid, not null, FK -> Users.Id (Restrict)
- CancelledByUserId: uuid, null, FK -> Users.Id (Restrict)
- CancellationReason: varchar(500), null
- CreatedAt: timestamptz, not null, default NOW()
- CompletedAt: timestamptz, null
- CancelledAt: timestamptz, null
- UpdatedAt: timestamptz, not null, default NOW()

## SaleItems
- Id: uuid, PK, not null
- SaleId: uuid, not null, FK -> Sales.Id (Cascade)
- ProductId: uuid, not null, FK -> Products.Id (Restrict)
- ProductNameSnapshot: varchar(200), not null
- Sku: varchar(50), not null
- Unit: varchar(20), not null
- Quantity: numeric(18,3), not null
- UnitPrice: numeric(18,2), not null
- UnitCostSnapshot: numeric(18,2), null
- DiscountAmount: numeric(18,2), not null
- LineTotal: numeric(18,2), not null
- CreatedAt: timestamptz, not null, default NOW()

## Payments
- Id: uuid, PK, not null
- SaleId: uuid, not null, FK -> Sales.Id (Cascade)
- PaymentMethod: varchar(20), not null
- Amount: numeric(18,2), not null
- ReferenceNumber: varchar(100), null
- PaymentStatus: varchar(20), not null
- ReceivedByUserId: uuid, not null, FK -> Users.Id (Restrict)
- PaidAt: timestamptz, not null
- CreatedAt: timestamptz, not null, default NOW()

## AuditLogs
- Id: uuid, PK, not null
- UserId: uuid, null, FK -> Users.Id (SetNull)
- Username: varchar(100), null
- Action: varchar(100), not null
- EntityType: varchar(100), not null
- EntityId: varchar(100), null
- Timestamp: timestamptz, not null, default NOW()
- Success: boolean, not null, default true
- RequestId: varchar(100), null
- IpAddress: varchar(50), null
- Metadata: jsonb, null

Note: Column nullability/default details are inferred from EF Core configuration and migrations. PostgreSQL system columns are not listed.