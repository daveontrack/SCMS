# SCMS Phase 9.6.3 – Customer Insights Frontend Report

## Pages and components created/modified
- frontend/src/pages/CustomersPage.jsx (purchase history)
- frontend/src/pages/DashboardPage.jsx (Top Customers, Repeat Customers widgets)
- frontend/src/services/customerService.js
- frontend/src/services/reportService.js

## Actual API endpoints used
- GET /api/v1/customers/{id}/sales
- GET /api/v1/reports/top-customers
- GET /api/v1/reports/repeat-customers

## Features implemented
- Customer purchase history with pagination.
- Top Customers widget.
- Repeat Customers widget.

## Role permissions
- Admin/Manager see insights widgets.
- Cashier sees customer sales history.

## Test results
- Frontend tests: 14 passed.

## Build results
- Production build succeeded.

## Real backend verification
- Verified against Supabase.

## Remaining limitations
- No charts for customer trends.