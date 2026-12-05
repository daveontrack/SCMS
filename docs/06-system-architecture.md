# 06 – System Architecture

## 1. Overview

SCMS uses a layered, monolithic architecture: a React single-page application (SPA) frontend communicating via REST with an ASP.NET Core Web API backend, which uses Entity Framework Core to access PostgreSQL on Supabase. Single branch, single deployable backend.

## 2. Architecture Diagram (Logical)

```
[React SPA] --HTTPS/JSON--> [ASP.NET Core Web API] --EF Core/Npgsql--> [PostgreSQL (Supabase)]
                                    |
                                    +-- JWT Auth, RBAC, Validation, Transactions
```

## 3. Components and Responsibilities

### 3.1 Frontend (React)
- Render UI, handle user interactions.
- Manage client state (auth token, cart/draft sale).
- Call backend REST APIs via HTTP.
- Display validation errors.
- Never store secrets or DB credentials.
- Never perform security decisions solely on client.

### 3.2 Backend (ASP.NET Core Web API)
- Expose REST endpoints.
- Authenticate users (JWT) and authorize by role.
- Validate all inputs server-side.
- Execute business logic and transactions.
- Access database via EF Core.
- Produce structured logs and audit entries.

### 3.3 Database (PostgreSQL / Supabase)
- Persist all data.
- Enforce constraints (unique SKU, FKs, non-negative stock).
- Support transactions.
- Managed backups via Supabase.

### 3.4 ORM (EF Core + Npgsql)
- Map entities to tables.
- Manage migrations (future).
- Execute transactional operations.

## 4. Layers (Backend)

1. **API Layer** – Controllers/Endpoints, request/response DTOs, auth.
2. **Application Layer** – Use cases, business rules, validation orchestration.
3. **Domain Layer** – Entities, value objects, domain rules.
4. **Infrastructure Layer** – EF Core DbContext, repositories, external services.

> Note: For a beginner-friendly project, layers may be simplified initially (e.g., controllers + services + DbContext) while keeping separation of concerns.

## 5. System Modules

| Module | Responsibility |
| --- | --- |
| Auth | Login, JWT issuance, password hashing/verification. |
| Users | Employee account CRUD, role assignment, activation. |
| Products | Product & category management. |
| Customers | Customer CRUD and history. |
| Sales | Draft/completion/cancellation of sales, line items, totals. |
| Purchases | Purchase records and receiving. |
| Inventory | Stock tracking and movements, adjustments. |
| Payments | Payment recording and status. |
| Reports | Sales, stock, payment summaries. |
| Audit | Audit log recording. |

## 6. API Overview

- Base path: `/api/v1`
- Format: JSON over HTTP/HTTPS.
- Auth: Bearer JWT in Authorization header.
- See `09-api-design-overview.md`.

## 7. Security Architecture

- JWT-based authentication.
- Role-based authorization policies.
- Server-side validation.
- Secrets in environment/config, not source.
- HTTPS in production.
- See `11-security-standards.md`.

## 8. Data Flow Example (Sale Completion)

1. Cashier adds items → frontend sends POST to create draft sale.
2. Backend validates stock and creates sale + items in transaction.
3. Cashier applies payment → payment recorded.
4. Complete sale → backend transaction: set status Completed, decrease stock, create stock movements, validate payment total.
5. On any failure → rollback; no partial changes.

## 9. Deployment (Future)

- Backend: host on a Windows/Linux server or cloud (TBD).
- Frontend: static hosting (TBD).
- Database: Supabase (managed).
- Secrets via environment variables.

## 10. Assumptions

- Single backend instance initially.
- No message queue / microservices.
- No caching layer initially.
