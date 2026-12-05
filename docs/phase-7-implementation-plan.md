# SCMS Phase 7 – Business Dashboard, Reports & Analytics: Implementation Plan

Status: PLAN ONLY. No code, migration, or database changes made.

## 1. Existing architecture inspection
- Entities: User, Category, Product, Customer, Supplier, StockMovement, PurchaseOrder/PurchaseOrderItem, PurchaseReceiving*, Sale/SaleItem/Payment.
- Services: InventoryService (stock + movements + reversal + reconcile), PurchaseService, SaleService.
- DbContext indexes listed (see AppDbContext). Sales indexed by Status, CustomerId, SoldByUserId, CreatedAt. SaleItems by SaleId, ProductId. Payments by SaleId, Method, Status. StockMovements by ProductId, CreatedAt, ProductId+CreatedAt, PerformedByUserId, MovementType, ReferenceType+ReferenceId, ReversesMovementId. Purchases by SupplierId, Status, PurchaseDate.
- Read-only queries should use AsNoTracking; aggregates via LINQ GroupBy/Sum/Count.
- No caching infrastructure; avoid adding unless justified. Plan: no caching in Phase 7 (queries are aggregate and date-scoped).

## 2. Dashboard requirements
Endpoint: GET /api/v1/dashboard/summary?from=&to= (default today UTC).
Response:
- TodaySalesRevenue: sum Sale.TotalAmount where Status=Completed and CompletedAt date = today.
- TodayCompletedSalesCount: count.
- TotalProducts: count Products (IsActive optional).
- TotalCustomers: count.
- TotalSuppliers: count (IsActive optional).
- LowStockCount: products where LowStockThreshold.HasValue && CurrentStock <= threshold.
- OutOfStockCount: products where CurrentStock <= 0.
- RecentSales: last 5 completed sales (SaleNumber, CompletedAt, TotalAmount, SoldBy).
- RecentPurchases: last 5 purchases (PurchaseNumber, Status, TotalAmount, Supplier).
- SalesTrend: last 7 days daily revenue + count.
- PurchaseTrend: last 7 days daily purchase total + count.
- PaymentMethodSummary: totals by method for completed sales in range.

## 3. Sales reports
Endpoint: GET /api/v1/reports/sales?from=&to=&groupBy=day|week|month&customerId=&soldBy=&status=
- Daily/weekly/monthly aggregation: period label, revenue (sum TotalAmount), transaction count, average sale value (revenue/count).
- Cancelled sales excluded from revenue; separate cancelled count/amount.
- Best-selling products: GET /api/v1/reports/top-products?from=&to=&limit= (default 10): ProductId, Name, Sku, QuantitySold, Revenue, sorted desc.
- Sales by category: GET /api/v1/reports/sales-by-category?from=&to=.
- Sales by cashier: GET /api/v1/reports/sales-by-cashier?from=&to=.
- Sales by payment method: GET /api/v1/reports/sales-by-payment-method?from=&to=.

## 4. Inventory reports
- GET /api/v1/reports/inventory/stock-levels (paginated, filters categoryId, lowStockOnly, isActive).
- GET /api/v1/reports/inventory/low-stock.
- GET /api/v1/reports/inventory/out-of-stock.
- GET /api/v1/reports/inventory/movements?from=&to=&productId=&type= (paginated).
- GET /api/v1/reports/inventory/reconciliation (reuse ReconcileAsync).
- Inventory valuation: sum (CurrentStock * CostPrice) for active products, only where cost data exists (CostPrice >=0). Reported as estimate.

## 5. Purchase reports
- GET /api/v1/reports/purchases?from=&to=&supplierId=&status= (paginated list + totals).
- GET /api/v1/reports/purchases/summary?from=&to= (total purchases, received, partial, outstanding quantity, spending).
- GET /api/v1/reports/purchases/by-supplier?from=&to=.
- GET /api/v1/reports/purchases/receiving-history?from=&to= (paginated).

## 6. Financial reports
- GET /api/v1/reports/payments?from=&to= (totals by method, cash/bank/telebirr/chapa collected, total collected).
- GET /api/v1/reports/profitability?from=&to= (revenue, purchase spending, estimated gross profit = revenue - COGS estimate using UnitCostSnapshot on SaleItems; only if snapshots present). Clearly label as estimate; note recorded vs verified payments.

## 7. Authorization matrix
- Dashboard summary: Administrator, Manager, Cashier, InventoryStaff (InventoryStaff sees inventory-focused; but allow view of summary with sales? Plan: allow all authenticated; restrict financial reports).
- Sales reports: Administrator, Manager, Cashier (cashier own? Plan: cashier sees all sales reports but no profitability).
- Inventory reports: Administrator, Manager, InventoryStaff.
- Purchase reports: Administrator, Manager.
- Payment/profitability reports: Administrator, Manager only.

Enforce per endpoint.

## 8. Performance
- AsNoTracking on all report queries.
- Date filters on indexed columns (CreatedAt, CompletedAt, PurchaseDate).
- Aggregate in DB (GroupBy) not in memory.
- Pagination on list endpoints (max 100).
- Avoid N+1: use Include only where needed; for top products group by ProductId.
- No caching in Phase 7.

## 9. DTOs
DashboardSummaryResponse, SalesTrendPoint, RecentSaleResponse, RecentPurchaseResponse, PaymentMethodSummary, SalesReportRow, TopProductResponse, SalesByCategoryResponse, SalesByCashierResponse, StockLevelResponse, MovementReportRow, PurchaseSummaryResponse, PurchaseBySupplierResponse, ReceivingHistoryResponse, PaymentSummaryResponse, ProfitabilityResponse.

## 10. Migration
No migration required (read-only over existing schema). Optional index additions if needed:
- Sales: (Status, CompletedAt) composite.
- Purchases: (Status, PurchaseDate) composite.
But plan says avoid unnecessary migrations; evaluate during implementation. If added, additive migration `AddReportIndexes`.

## 11. Test plan
- Correct sales totals; cancelled excluded.
- Date boundaries (from/to inclusive).
- Daily/weekly/monthly grouping.
- Payment method totals.
- Top products ordering/quantities.
- Low-stock/out-of-stock counts.
- Purchase summaries/outstanding.
- Role access (403 for unauthorized).
- Empty data handling (zeros, empty arrays).
- Performance smoke (large dataset) optional.

## 12. Risks and limitations
- Gross profit estimate depends on UnitCostSnapshot; may be null.
- Recorded payments not verified externally.
- No tax.
- Single-branch only.
- InMemory tests cannot prove query performance; PostgreSQL manual verification.

## 13. Implementation sequence
1. Create DTOs.
2. Create IReportService/ReportService (and IDashboardService).
3. Controller(s): DashboardController, ReportsController.
4. Register services.
5. Add tests.
6. Optional index migration.
7. Manual Supabase verification.
8. Documentation report.

Stop after plan; await approval.