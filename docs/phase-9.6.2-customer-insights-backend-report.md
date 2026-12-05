# SCMS Phase 9.6.2 – Customer Insights Backend Report

## Files created and modified
- backend/SCMS.Api/Controllers/CustomersController.cs (added GET {id}/sales)
- backend/SCMS.Api/Controllers/ReportsController.cs (added top-customers, repeat-customers)
- backend/SCMS.Api/Services/IReportService.cs
- backend/SCMS.Api/Services/ReportService.cs
- backend/SCMS.Api/DTOs/ReportDtos.cs (TopCustomerResponse)

## New API endpoints
- GET /api/v1/customers/{id}/sales
- GET /api/v1/reports/top-customers
- GET /api/v1/reports/repeat-customers

## Query and calculation logic
- Completed sales only.
- Repeat customers: >=2 completed sales.
- Uses Sale.TotalAmount.

## Cancellation and split-payment handling
- Cancelled sales excluded.
- Split payments do not duplicate sales (group by sale).

## Authorization rules
- Customer sales: Admin, Manager, Cashier.
- Top/repeat customers: Admin, Manager.

## Migrations and indexes
- No new migrations.

## Automated test results
- Backend tests: 118 passed.

## Supabase verification results
- Customer sales endpoint: 200, totalCount 1.
- Top customers: 200, 1 result.
- Repeat customers: 200.

## Build results
- 0 errors, 0 warnings.

## Remaining limitations
- No activity timeline, loyalty, feedback, follow-ups.