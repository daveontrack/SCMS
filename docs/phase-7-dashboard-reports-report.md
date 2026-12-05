# SCMS Phase 7 – Dashboard, Reports & Analytics

## Implemented features
- Dashboard summary (today revenue/count, totals, low/out-of-stock, inventory value, recent sales/purchases, trends, payment methods).
- Sales trend (7 days), recent sales/purchases.
- Sales reports: daily/weekly/monthly grouping, top products, by category, by cashier, by payment method.
- Inventory reports: stock levels, low-stock, out-of-stock, movements, reconciliation.
- Purchase reports: summary, by supplier, receiving history, report list.
- Financial reports: payment collections by method, profitability estimate.

## API endpoints
Dashboard:
- GET /api/v1/dashboard/summary
- GET /api/v1/dashboard/sales-trend
- GET /api/v1/dashboard/recent-sales
- GET /api/v1/dashboard/recent-purchases

Reports:
- GET /api/v1/reports/sales
- GET /api/v1/reports/top-products
- GET /api/v1/reports/sales-by-category
- GET /api/v1/reports/sales-by-cashier
- GET /api/v1/reports/sales-by-payment-method
- GET /api/v1/reports/inventory
- GET /api/v1/reports/low-stock
- GET /api/v1/reports/out-of-stock
- GET /api/v1/reports/movements
- GET /api/v1/reports/reconciliation
- GET /api/v1/reports/purchases
- GET /api/v1/reports/purchases/summary
- GET /api/v1/reports/purchases/by-supplier
- GET /api/v1/reports/purchases/receiving-history
- GET /api/v1/reports/payments
- GET /api/v1/reports/profitability

## Dashboard metric definitions
- TodaySalesRevenue: sum Sale.TotalAmount where Status=Completed and CompletedAt in today (UTC).
- TodayCompletedSalesCount: count of such sales.
- TotalProducts/Customers/Suppliers: counts.
- LowStockCount: products with threshold and CurrentStock <= threshold.
- OutOfStockCount: CurrentStock <= 0.
- CurrentInventoryValue: sum CurrentStock * CostPrice.
- RecentSales/RecentPurchases: last 5.
- SalesTrend/PurchaseTrend: last 7 days.
- PaymentMethodSummary: totals by method for today.

## Report formulas
- SalesReportRow: Revenue = sum TotalAmount of completed sales in period; TransactionCount; AverageSaleValue = Revenue/Count; CancelledRevenue/CancelledCount separate.
- TopProduct: quantity sold and revenue grouped by product.
- SalesByCategory: revenue/qty/count by product category.
- SalesByCashier: revenue/count/avg by SoldByUser.
- Payment summary: total collected, by method (cash/bank/telebirr/chapa), sales revenue, purchase spending, estimated gross profit = revenue - COGS (UnitCostSnapshot * quantity).

## Authorization matrix
- Dashboard: all authenticated roles.
- Sales reports: Administrator, Manager, Cashier.
- Sales by cashier: Administrator, Manager.
- Inventory reports: Administrator, Manager, InventoryStaff.
- Purchase reports: Administrator, Manager.
- Payments/profitability: Administrator, Manager.

## Date and timezone handling
- Query parameters bound as Unspecified; converted to UTC in services.
- Date ranges use inclusive start (from.Date 00:00 UTC) and exclusive end (to.Date + 1 day 00:00 UTC).
- Daily grouping by UTC date.

## Database query strategy
- AsNoTracking on all read queries.
- Database-side aggregation (GroupBy, Sum, Count).
- Pagination max 100.
- Existing indexes used; no new migration added.

## Index changes
- None (existing indexes sufficient).

## Test results
- Build: 0 errors.
- Tests: 111 passed, 0 failed (94 previous + 17 new report tests).

## Build results
- `dotnet build SCMS.sln`: 0 errors.

## Known limitations
- Gross profit estimate depends on UnitCostSnapshot; may be null.
- Recorded Telebirr/Chapa payments not independently verified.
- No tax/VAT calculations.
- Single-branch only.
- InMemory tests cannot prove PostgreSQL date/time behavior; manual verification done.