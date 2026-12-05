# 01 – Project Overview

## 1. Project Name

**Sales and Customer Management System (SCMS)**

## 2. Project Purpose

SCMS is a retail management application designed for a single-branch Ethiopian supermarket or retail shop. Its purpose is to help shop staff manage products, stock, customers, sales, purchases, and payments in one place, replacing manual paper-based processes.

## 3. Business Context

The target business is a small-to-medium Ethiopian retail shop operating in Ethiopian Birr (ETB). Operations are single-branch. Staff roles include Administrator, Manager, Cashier, and Inventory Staff. The system must be simple, reliable, and affordable.

## 4. Target Users

| Role | Description |
| --- | --- |
| Administrator | Creates and manages employee accounts; full system access. |
| Manager | Oversees sales, inventory, purchases, and reports. |
| Cashier | Processes sales and payments at checkout. |
| Inventory Staff | Manages products and stock. |

## 5. High-Level Features

- User authentication and role-based authorization.
- Product and category management.
- Customer management.
- Sales and checkout with multiple payment methods.
- Purchase / receiving workflow.
- Inventory and stock tracking.
- Payment recording.
- Basic reporting (sales, stock, payments).
- Audit trail for transactions.

## 6. Technology Stack (Fixed)

- Frontend: React
- Backend: ASP.NET Core Web API
- Language: C#
- Database: PostgreSQL on Supabase
- ORM: Entity Framework Core
- Provider: Npgsql
- API style: REST
- Communication: HTTP/HTTPS, JSON
- Dev environment: Windows
- AI dev environment: Google Antigravity

## 7. Phase 1 Status

Phase 1 covers project foundation and overview only. No production application code, controllers, or database migrations have been created. All deliverables are documentation and scaffolding.

## 8. Document Index

See `README.md` for the full documentation list.

## 9. Key Business Rules (Summary)

- Product SKU must be unique within the business.
- Financial values use decimal precision.
- Product stock cannot become negative.
- Completed sales must have valid payment records.
- Received purchases increase stock; completed sales decrease stock.
- Cancelled transactions require reversal records.
- Historical financial transactions are never silently deleted.
- Every transaction records its responsible employee.
- Sale + stock updates are transactional.
- Passwords are never stored in plaintext.
- Database credentials / secret keys are never exposed in React.

## 10. Assumptions

- Single branch only; no multi-branch support in initial scope.
- Single currency (ETB); no multi-currency.
- English-only UI initially.
- Telebirr and Chapa integrations are future work; credentials are not yet available.
- No offline mode in initial scope.

## 11. Out of Scope (Phase 1)

- Application code generation.
- Database migrations.
- External payment API integration.
- Multi-branch / multi-tenant.
- Mobile applications.
