# SCMS Phase 9.7.2 – Customer Activity Timeline Backend Report

## Files created and modified
- backend/SCMS.Api/Models/ActivityType.cs
- backend/SCMS.Api/Models/CustomerActivity.cs
- backend/SCMS.Api/Data/AppDbContext.cs
- backend/SCMS.Api/DTOs/CustomerActivityDtos.cs
- backend/SCMS.Api/Services/ICustomerActivityService.cs
- backend/SCMS.Api/Services/CustomerActivityService.cs
- backend/SCMS.Api/Controllers/CustomerActivitiesController.cs
- backend/SCMS.Api/Program.cs
- Migration: 20261205203248_AddCustomerActivities

## Entity and database design
- CustomerActivity with required CreatedByUserId, restrictive FKs.

## Migration details
- Applied to Supabase successfully.

## API endpoints and DTOs
- GET/POST/PUT /api/v1/customers/{id}/activities

## Authorization (actual status codes)
- Admin: view/create/edit 200/201
- Manager: view/create/edit others 200
- Cashier: view/create/edit own 200; edit other 403
- InventoryStaff: all 403
- Unauthenticated: 401

## Audit logging
- Create/Update logged in AuditLogs (verified via DB).

## Supplementary verification
- Invalid assigned user: 404
- Type filter: count 1
- Date filter: count 2
- Pagination: 1 item, total 2
- Newest-first: true
- Nonexistent customer list: 404 (after fix)
- Invalid subject: 400

## Automated tests
- No new CustomerActivity-specific automated tests added.
- Existing backend suite: 118 passed, 0 failed (InMemory).

## Supabase verification
- Create 201, list, update 200, audit rows present.

## Build results
- 0 errors.

## Remaining limitations
- No frontend yet; no delete; no status/due date; timezone UTC only.