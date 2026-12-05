# SCMS Phase 9.6 – Customer Insights Report

## Backend changes
- Added GET /api/v1/customers/{id}/sales (paginated).
- Added GET /api/v1/reports/top-customers (admin/manager).
- Top customers uses completed sales only, excludes cancelled.

## Frontend changes
- Customer details shows recent sales.
- Dashboard shows Top Customers widget for admin/manager.

## Verification
- Customer sales endpoint: 200, totalCount 1.
- Top customers endpoint: 200, 1 result.
- Build: 0 errors.
- Tests: backend 118 passed; frontend 14 passed.

## Remaining limitations
- No activity timeline, segmentation, loyalty, feedback, follow-ups, or discount management yet.