# 09 – API Design Overview

## 1. Style

- REST over HTTP/HTTPS, JSON request/response bodies.
- Base path: `/api/v1`.
- Authentication: `Authorization: Bearer <JWT>`.

## 2. Conventions

- Resource-oriented URLs (plural nouns).
- HTTP methods: GET (read), POST (create), PUT/PATCH (update), DELETE (deactivate where applicable).
- Status codes: 200 OK, 201 Created, 204 No Content, 400 Bad Request, 401 Unauthorized, 403 Forbidden, 404 Not Found, 409 Conflict, 500 Server Error.
- Errors returned as JSON with message and (optional) validation errors.
- Pagination for list endpoints (page, pageSize).
- Dates in ISO 8601 (UTC).

## 3. Endpoint Groups (No Controllers Implemented Yet)

### 3.1 Auth
- POST /api/v1/auth/login
- POST /api/v1/auth/change-password
- POST /api/v1/auth/logout (client-side token removal; optional)

### 3.2 Users (Administrator)
- GET /api/v1/users
- GET /api/v1/users/{id}
- POST /api/v1/users
- PUT /api/v1/users/{id}
- PATCH /api/v1/users/{id}/activate
- PATCH /api/v1/users/{id}/deactivate

### 3.3 Categories
- GET /api/v1/categories
- GET /api/v1/categories/{id}
- POST /api/v1/categories
- PUT /api/v1/categories/{id}
- PATCH /api/v1/categories/{id}/deactivate

### 3.4 Products
- GET /api/v1/products
- GET /api/v1/products/{id}
- POST /api/v1/products
- PUT /api/v1/products/{id}
- PATCH /api/v1/products/{id}/deactivate
- GET /api/v1/products/search?q=

### 3.5 Customers
- GET /api/v1/customers
- GET /api/v1/customers/{id}
- POST /api/v1/customers
- PUT /api/v1/customers/{id}
- PATCH /api/v1/customers/{id}/deactivate
- GET /api/v1/customers/{id}/sales

### 3.6 Sales
- GET /api/v1/sales
- GET /api/v1/sales/{id}
- POST /api/v1/sales (create draft)
- POST /api/v1/sales/{id}/items
- PUT /api/v1/sales/{id}/items/{itemId}
- DELETE /api/v1/sales/{id}/items/{itemId}
- POST /api/v1/sales/{id}/payments
- POST /api/v1/sales/{id}/complete
- POST /api/v1/sales/{id}/cancel

### 3.7 Purchases
- GET /api/v1/purchases
- GET /api/v1/purchases/{id}
- POST /api/v1/purchases
- POST /api/v1/purchases/{id}/receive
- POST /api/v1/purchases/{id}/cancel

### 3.8 Inventory
- GET /api/v1/inventory/stock
- GET /api/v1/inventory/movements
- POST /api/v1/inventory/adjustments

### 3.9 Payments
- GET /api/v1/payments
- GET /api/v1/payments/{id}

### 3.10 Reports
- GET /api/v1/reports/sales-summary
- GET /api/v1/reports/stock-levels
- GET /api/v1/reports/payment-summary

### 3.11 Audit
- GET /api/v1/audit-logs

## 4. Authorization

- Each endpoint group requires specific roles (see permission matrix).
- Enforced via JWT claims and server-side policies.

## 5. Validation

- Server-side validation for all inputs.
- DTO validation attributes / FluentValidation (future decision).

## 6. Versioning

- URL versioning (`/api/v1`).
- Future versions via `/api/v2` if needed.

## 7. Assumptions

- No GraphQL; REST only.
- No real-time (websockets) initially.
- Telebirr/Chapa endpoints are for recording payments; external API integration is future.

## Inventory Management Endpoints (Phase 4.2)

Base: /api/v1/inventory (and /api/inventory)

- GET /stock?productId&categoryId&lowStock&isActive&page&pageSize
- GET /stock/{productId}
- GET /movements?productId&movementType&from&to&performedBy&page&pageSize
- GET /movements/{id}
- POST /adjustments (Admin/Manager/InventoryStaff)
- POST /movements/{id}/reverse (Admin/Manager)
- GET /low-stock
- PUT /thresholds/{productId} (Admin/Manager)
- GET /reconcile (Admin/Manager)
