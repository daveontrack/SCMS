# SCMS Logical Entity-Relationship Diagram (ERD)

Render with any Mermaid-compatible viewer. Cardinalities: `||` exactly one, `o{` zero or more, `o|` zero or one, `|{` one or more.

```mermaid
erDiagram
    USERS ||--o{ CATEGORIES : "creates (audit)"
    USERS ||--o{ PRODUCTS : "creates (audit)"
    USERS ||--o{ CUSTOMERS : "creates (audit)"
    USERS ||--o{ SUPPLIERS : "creates (audit)"
    CATEGORIES ||--o{ PRODUCTS : "has"
    PRODUCTS ||--o{ STOCK_MOVEMENTS : "tracked by"
    PRODUCTS ||--o{ PURCHASE_ORDER_ITEMS : "ordered in"
    PRODUCTS ||--o{ SALE_ITEMS : "sold in"
    PRODUCTS o|--o{ DISCOUNTS : "targeted by"
    CUSTOMERS ||--o{ SALES : "places"
    CUSTOMERS ||--o| LOYALTY_ACCOUNTS : "has (optional)"
    CUSTOMERS ||--o{ CUSTOMER_ACTIVITIES : "has"
    CUSTOMERS ||--o{ CUSTOMER_FEEDBACKS : "gives"
    CUSTOMERS ||--o{ FOLLOW_UPS : "has"
    SUPPLIERS ||--o{ PURCHASE_ORDERS : "supplies"
    PURCHASE_ORDERS ||--o{ PURCHASE_ORDER_ITEMS : "contains"
    PURCHASE_ORDERS ||--o{ PURCHASE_RECEIVINGS : "received against"
    PURCHASE_ORDER_ITEMS ||--o{ PURCHASE_RECEIVING_ITEMS : "received as"
    PURCHASE_RECEIVINGS ||--o{ PURCHASE_RECEIVING_ITEMS : "contains"
    SALES ||--o{ SALE_ITEMS : "contains"
    SALES ||--o{ PAYMENTS : "paid by"
    SALES o|--o{ LOYALTY_TRANSACTIONS : "generates"
    SALES o|--o{ DISCOUNTS : "uses"
    LOYALTY_ACCOUNTS ||--o{ LOYALTY_TRANSACTIONS : "records"
    USERS ||--o{ SALES : "sells (SoldBy)"
    USERS ||--o{ PAYMENTS : "receives (ReceivedBy)"
    USERS ||--o{ PURCHASE_ORDERS : "creates (CreatedBy)"
    USERS ||--o{ STOCK_MOVEMENTS : "performs (PerformedBy)"
    USERS ||--o{ AUDIT_LOGS : "acts (UserId)"
    USERS ||--o{ CUSTOMER_ACTIVITIES : "creates (CreatedBy)"
    USERS o|--o{ CUSTOMER_ACTIVITIES : "assigned (AssignedTo, optional)"
    USERS ||--o{ CUSTOMER_FEEDBACKS : "creates (CreatedBy)"
    USERS o|--o{ CUSTOMER_FEEDBACKS : "assigned (AssignedTo, optional)"
    USERS ||--o{ FOLLOW_UPS : "creates (CreatedBy)"
    USERS ||--o{ FOLLOW_UPS : "assigned (AssignedTo)"
    USERS ||--o{ DISCOUNTS : "creates (CreatedBy)"
    USERS ||--o{ LOYALTY_TRANSACTIONS : "creates (CreatedBy)"
    CATEGORIES o|--o{ DISCOUNTS : "targeted by"
    STOCK_MOVEMENTS ||--o| STOCK_MOVEMENTS : "reverses (ReversesMovementId, optional)"
    SALES o|--o{ DISCOUNTS : "uses (DiscountId, optional)"

    USERS {
        uuid Id PK
        varchar Username UK
        varchar Email UK
        varchar PasswordHash
        varchar Role
        boolean IsActive
    }
    CATEGORIES {
        uuid Id PK
        varchar Name UK
        boolean IsActive
    }
    PRODUCTS {
        uuid Id PK
        varchar Sku UK
        varchar Name
        uuid CategoryId FK
        numeric CostPrice
        numeric SellingPrice
        numeric CurrentStock
        boolean IsActive
    }
    CUSTOMERS {
        uuid Id PK
        varchar Name
        varchar Phone
        boolean IsActive
    }
    SUPPLIERS {
        uuid Id PK
        varchar Name UK
        boolean IsActive
    }
    STOCK_MOVEMENTS {
        uuid Id PK
        uuid ProductId FK
        varchar MovementType
        numeric QuantityChange
        uuid PerformedByUserId FK
        uuid ReversesMovementId FK
        timestamptz CreatedAt
    }
    PURCHASE_ORDERS {
        uuid Id PK
        varchar PurchaseNumber UK
        uuid SupplierId FK
        varchar Status
        numeric TotalAmount
        uuid CreatedByUserId FK
    }
    PURCHASE_ORDER_ITEMS {
        uuid Id PK
        uuid PurchaseOrderId FK
        uuid ProductId FK
        numeric OrderedQuantity
        numeric ReceivedQuantity
        numeric UnitCost
    }
    PURCHASE_RECEIVINGS {
        uuid Id PK
        varchar ReceivingNumber UK
        uuid PurchaseId FK
        uuid ReceivedByUserId FK
    }
    PURCHASE_RECEIVING_ITEMS {
        uuid Id PK
        uuid PurchaseReceivingId FK
        uuid PurchaseItemId FK
        numeric QuantityReceived
    }
    SALES {
        uuid Id PK
        varchar SaleNumber UK
        uuid CustomerId FK
        varchar Status
        numeric Subtotal
        numeric DiscountAmount
        numeric TaxAmount
        numeric TotalAmount
        numeric PaidAmount
        uuid SoldByUserId FK
        uuid CancelledByUserId FK
        uuid DiscountId FK
    }
    SALE_ITEMS {
        uuid Id PK
        uuid SaleId FK
        uuid ProductId FK
        varchar ProductNameSnapshot
        varchar Sku
        numeric Quantity
        numeric UnitPrice
        numeric LineTotal
    }
    PAYMENTS {
        uuid Id PK
        uuid SaleId FK
        varchar PaymentMethod
        numeric Amount
        varchar PaymentStatus
        uuid ReceivedByUserId FK
        varchar IdempotencyKey UK
    }
    AUDIT_LOGS {
        uuid Id PK
        uuid UserId FK
        varchar Action
        varchar EntityType
        varchar EntityId
        timestamptz Timestamp
    }
    CUSTOMER_ACTIVITIES {
        uuid Id PK
        uuid CustomerId FK
        varchar ActivityType
        varchar Subject
        uuid CreatedByUserId FK
        uuid AssignedToUserId FK
    }
    LOYALTY_ACCOUNTS {
        uuid Id PK
        uuid CustomerId UK,FK
        integer PointsBalance
    }
    LOYALTY_TRANSACTIONS {
        uuid Id PK
        uuid LoyaltyAccountId FK
        uuid SaleId FK
        varchar Type
        integer Points
        uuid CreatedByUserId FK
    }
    DISCOUNTS {
        uuid Id PK
        varchar Name
        varchar Type
        varchar Scope
        numeric Value
        uuid ProductId FK
        uuid CategoryId FK
        uuid CreatedByUserId FK
    }
    CUSTOMER_FEEDBACKS {
        uuid Id PK
        uuid CustomerId FK
        varchar Type
        varchar Subject
        varchar Status
        uuid AssignedToUserId FK
        uuid CreatedByUserId FK
    }
    FOLLOW_UPS {
        uuid Id PK
        uuid CustomerId FK
        varchar Title
        uuid AssignedToUserId FK
        uuid CreatedByUserId FK
        varchar Status
        timestamptz DueDate
    }
```

## Normalization notes

- All tables are in at least 3NF.
- Many-to-many relationships resolved with line-item/junction tables.
- Customer -> LoyaltyAccount is optional (0..1) because a loyalty account is created on demand.
- Draft sales may exist with zero sale items or payments.
- Discounts.ProductId and CategoryId are nullable (optional targeting).
- StockMovements.ReversesMovementId is optional self-reference.
