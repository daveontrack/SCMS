# SCMS Phase 9.5 – Customer Management Report

## Pages created
- frontend/src/pages/CustomersPage.jsx

## Service created
- frontend/src/services/customerService.js

## Features
- Customer listing with search, status filter, pagination.
- Create/edit customer forms with Zod validation.
- View customer details.
- Deactivate (admin/manager only).
- Role-based access: InventoryStaff blocked.

## Backend endpoints used
- GET/POST/PUT/PATCH customers

## Test results
- Frontend tests: 14 passed.

## Build results
- Production build succeeded.

## Real API verification
- Customer created and fetched; deactivate 204; InventoryStaff 403.

## Remaining limitations
- No customer purchase history endpoint available in backend.