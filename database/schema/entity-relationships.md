# SCMS Entity Relationships

- Product.CategoryId -> Categories.Id (Restrict)
- StockMovement.ProductId -> Products.Id (Restrict)
- StockMovement.PerformedByUserId -> Users.Id (Restrict)
- StockMovement.ReversesMovementId -> StockMovements.Id (Restrict)
- PurchaseOrder.SupplierId -> Suppliers.Id (Restrict)
- PurchaseOrder.CreatedByUserId -> Users.Id (Restrict)
- PurchaseOrderItem.PurchaseOrderId -> PurchaseOrders.Id (Cascade)
- PurchaseOrderItem.ProductId -> Products.Id (Restrict)
- PurchaseReceiving.PurchaseId -> PurchaseOrders.Id (Cascade)
- PurchaseReceiving.ReceivedByUserId -> Users.Id (Restrict)
- PurchaseReceivingItem.PurchaseReceivingId -> PurchaseReceivings.Id (Cascade)
- PurchaseReceivingItem.PurchaseItemId -> PurchaseOrderItems.Id (Restrict)
- Sale.CustomerId -> Customers.Id (Restrict)
- Sale.SoldByUserId -> Users.Id (Restrict)
- Sale.CancelledByUserId -> Users.Id (Restrict)
- SaleItem.SaleId -> Sales.Id (Cascade)
- SaleItem.ProductId -> Products.Id (Restrict)
- Payment.SaleId -> Sales.Id (Cascade)
- Payment.ReceivedByUserId -> Users.Id (Restrict)
- AuditLog.UserId -> Users.Id (SetNull)

Cascade deletes remove child line items when a parent sale/purchase/receiving is deleted. Restrict prevents deleting referenced master records. Audit history is preserved even if a user is deleted.