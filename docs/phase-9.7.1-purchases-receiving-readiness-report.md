# SCMS Phase 9.7.1 – Purchases & Receiving Readiness Report

## Endpoints
- GET /api/v1/purchases?status&supplierId&from&to&page=1&pageSize=20 (Admin/Manager/InventoryStaff/Cashier) -> 200
- GET /api/v1/purchases/{id} -> 200/404
- POST /api/v1/purchases (Admin/Manager) -> 201
- PUT /api/v1/purchases/{id} (Admin/Manager) -> 200/404
- POST /api/v1/purchases/{id}/order (Admin/Manager) -> 200
- POST /api/v1/purchases/{id}/receive (Admin/Manager/InventoryStaff) -> 200
- POST /api/v1/purchases/{id}/cancel (Admin/Manager) -> 204
- GET /api/v1/purchases/{id}/receivings (Admin/Manager/InventoryStaff/Cashier) -> 200

## Business rules
- New purchase Draft.
- Order changes Draft->Ordered.
- Update only Draft.
- Cancel not allowed if Received or PartiallyReceived.
- Receive requires Ordered/PartiallyReceived.
- Partial/full receiving supported.
- Quantity cannot exceed remaining.
- Receiving transactional.
- Purchase number PO-YYYYMMDD-XXXXXX.
- Receiving number RCV-...

## Pagination
- page default 1, pageSize default 20, max 100.
- Filters: status, supplierId, from, to.
- No search param.

## Frontend integration points
- SuppliersPage, InventoryPage, router, roles, formatETB.

## Proposed frontend
- PurchasesPage list with filters.
- Purchase create form.
- Purchase details + receive form + receiving history.