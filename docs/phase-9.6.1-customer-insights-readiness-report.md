# SCMS Phase 9.6.1 – Customer Insights Readiness Report

## Existing architecture inspection
- Customer, Sale, SaleItem, Payment entities exist.
- SaleService supports filtering by customerId.
- ReportService supports top products and sales reports.
- Pagination convention: page/pageSize with totalCount.

## Existing entities and relationships
- Sale.CustomerId -> Customers.Id (Restrict).
- SaleItem stores historical price snapshot.
- Payment records linked to Sale.

## Existing API endpoints
- GET /api/v1/customers
- GET /api/v1/customers/{id}
- GET /api/v1/sales?customerId=...
- GET /api/v1/reports/top-products

## Proposed endpoint contract
- GET /api/v1/customers/{id}/sales?page=&pageSize=
- GET /api/v1/reports/top-customers?from=&to=&limit=
- GET /api/v1/reports/repeat-customers?from=&to=&limit=

## Proposed DTO structures
- SaleResponse (existing)
- TopCustomerResponse { customerId, customerName, totalRevenue, salesCount, lastSaleDate }

## Customer insights calculation formulas
- Completed sales revenue = sum Sale.TotalAmount where Status=Completed.
- Repeat customer = completed sales count >= 2.
- Average sale value = total revenue / sales count.

## Authorization design
- Customer sales history: Administrator, Manager, Cashier.
- Top/repeat customers: Administrator, Manager.

## Database/index impact
- Sales.CustomerId indexed (existing).
- No new migrations required.

## Frontend implementation plan
- Customer details: purchase history list.
- Dashboard: Top Customers and Repeat Customers widgets.

## Automated and manual testing plan
- Backend unit tests + Supabase manual verification.

## Risks and unresolved questions
- UTC vs Africa/Addis_Ababa date handling.
- No customer activity/loyalty entities yet.

## Recommended implementation sequence
- Phase 9.6.2 backend, 9.6.3 frontend, 9.6.4 verification.