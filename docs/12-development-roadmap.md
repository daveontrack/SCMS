# 12 – Development Roadmap

## 1. Overview

Phased approach. Phase 1 (foundation) is complete. Subsequent phases implement the application. No Phase 2 work should start until explicitly instructed.

## 2. Phases

### Phase 1 – Project Foundation and Overview (Complete)
- Documentation and scaffolding.
- Architecture, requirements, DB overview, security standards.

### Phase 2 – Backend Foundation
- Create ASP.NET Core Web API project.
- Configure EF Core + Npgsql + Supabase connection.
- Implement User entity, auth (JWT, password hashing).
- Implement role-based authorization.
- Initial migrations and seed Administrator.
- Basic health check endpoint.

### Phase 3 – Core Domain (Products, Categories, Customers)
- Entities + migrations.
- CRUD endpoints.
- Validation.
- Unit tests for business rules.

### Phase 4 – Sales & Payments
- Sale draft/items/payments/complete/cancel.
- Stock decrease + movements transactional.
- Payment validation.
- Integration tests.

### Phase 5 – Purchases & Inventory
- Purchase records + receiving.
- Stock increase + movements.
- Adjustments.
- Concurrency handling.

### Phase 6 – Reporting & Audit
- Sales/stock/payment reports.
- Audit log recording.
- Role-restricted access.

### Phase 7 – Frontend (React)
- Project setup.
- Auth screens.
- Product/customer/sales UI.
- Checkout flow.
- Reports UI.

### Phase 8 – Integration & Hardening
- End-to-end testing.
- Security review.
- Performance tuning.
- Backup/restore verification.
- Deployment.

## 3. Milestones

| Milestone | Deliverable |
| --- | --- |
| M1 | Backend running with auth + DB |
| M2 | Products/Customers CRUD |
| M3 | Sales end-to-end (with stock) |
| M4 | Purchases + inventory |
| M5 | Reports + audit |
| M6 | Frontend integrated |
| M7 | Hardened & deployable |

## 4. Testing Milestones

- Unit tests for business rules (stock, totals, validation).
- Integration tests for API endpoints and transactions.
- Concurrency tests for stock.
- Security tests (auth bypass, RBAC).
- End-to-end smoke tests.

## 5. C# Learning Roadmap (Alongside Implementation)

For a beginner, learn C#/ASP.NET Core incrementally with SCMS:

1. C# basics: types, classes, properties, methods, LINQ, async/await, nullable reference types.
2. .NET project structure: solutions, projects, NuGet.
3. ASP.NET Core: controllers/minimal APIs, routing, middleware, DI.
4. Entity Framework Core: DbContext, entities, migrations, relationships, transactions.
5. Authentication: JWT, password hashing (BCrypt).
6. Validation: data annotations / FluentValidation.
7. Testing: xUnit, mocking.
8. Logging and configuration.
9. Deployment basics.

Each phase of SCMS maps to learning topics above; build features while learning.

## 6. Assumptions

- Single developer initially; AI-assisted.
- Windows dev environment.
- Supabase for DB.
