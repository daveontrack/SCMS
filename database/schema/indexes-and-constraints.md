# SCMS Indexes and Constraints

## Indexes
- Categories.Name (unique)
- Products.Sku (unique)
- Products.Name
- Products.CategoryId
- Suppliers.Name (unique)
- StockMovements.ProductId
- StockMovements.CreatedAt
- StockMovements (ProductId, CreatedAt)
- StockMovements.PerformedByUserId
- StockMovements.MovementType
- StockMovements (ReferenceType, ReferenceId)
- StockMovements.ReversesMovementId (unique, filtered not null)
- PurchaseOrders.PurchaseNumber (unique)
- PurchaseOrders.SupplierId
- PurchaseOrders.Status
- PurchaseOrders.PurchaseDate
- PurchaseOrderItems.PurchaseOrderId
- PurchaseOrderItems.ProductId
- PurchaseReceivings.ReceivingNumber (unique)
- PurchaseReceivings.PurchaseId
- Sales.SaleNumber (unique)
- Sales.Status
- Sales.CustomerId
- Sales.SoldByUserId
- Sales.CreatedAt
- SaleItems.SaleId
- SaleItems.ProductId
- Payments.SaleId
- Payments.PaymentMethod
- Payments.PaymentStatus
- AuditLogs.Timestamp
- AuditLogs.UserId
- AuditLogs.EntityType
- AuditLogs (EntityType, EntityId)

## Unique constraints
Same as unique indexes listed above.

## Check constraints
- Products: CurrentStock >= 0; LowStockThreshold IS NULL OR >= 0; CostPrice >= 0; SellingPrice >= 0.
- StockMovements: QuantityChange <> 0.
- PurchaseOrders: Subtotal >= 0; DiscountAmount >= 0; TotalAmount >= 0; DiscountAmount <= Subtotal.
- PurchaseOrderItems: OrderedQuantity > 0; ReceivedQuantity >= 0; ReceivedQuantity <= OrderedQuantity; UnitCost >= 0; LineTotal >= 0.
- PurchaseReceivingItems: QuantityReceived > 0; UnitCostSnapshot >= 0.
- Sales: Subtotal/DiscountAmount/TaxAmount/TotalAmount/PaidAmount/ChangeAmount >= 0.
- SaleItems: Quantity > 0; UnitPrice >= 0; DiscountAmount >= 0; LineTotal >= 0.
- Payments: Amount > 0.

## Delete behaviors
- Restrict: Product, Customer, Supplier, User references.
- Cascade: SaleItems, Payments, PurchaseOrderItems, PurchaseReceivings, PurchaseReceivingItems.
- SetNull: AuditLog.UserId.