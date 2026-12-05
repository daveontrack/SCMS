# SCMS Phase 9.7.3 – Customer Activity Timeline Frontend Report

## Files created and modified
- frontend/src/services/customerActivityService.js
- frontend/src/pages/CustomersPage.jsx

## Components implemented
- Activity timeline in customer details.
- Create/edit activity modal.
- Type/date filters and pagination.

## API integration
- GET/POST/PUT /api/v1/customers/{id}/activities

## Form validation
- Subject required, max 200; description max 2000.

## Role-specific behavior
- InventoryStaff cannot view timeline.
- Edit button shown for admin/manager or creator.

## Automated test results
- Frontend tests: 14 passed.

## Build results
- Production build succeeded.

## Real backend verification
- Endpoints verified in Phase 9.7.2.

## Remaining limitations
- No delete; no advanced CRM features.