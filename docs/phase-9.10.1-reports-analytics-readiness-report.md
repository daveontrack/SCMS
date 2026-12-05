# SCMS Phase 9.10.1 – Reports & Analytics Readiness Report

## Backend endpoints
- ReportsController has sales, top products, sales by category/payment method, inventory, purchases, payments, profitability, etc.

## Frontend
- ReportsPage exists.
- DashboardPage exists.

## Role matrix
- Sales reports: Admin/Manager/Cashier.
- Purchase reports: Admin/Manager.
- Inventory reports: Admin/Manager/InventoryStaff.

## Known limitations
- Profitability endpoint returns PaymentSummaryResponse (possible defect).
- Timezone not explicitly handled.

## Baseline
- 17 files, 32 passed; build succeeded.