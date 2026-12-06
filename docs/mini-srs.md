# Mini Software Requirements Specification (Mini SRS)

## Sales and Customer Management System (SCMS)

**Document title:** Mini Software Requirements Specification (Mini SRS)  
**Project name:** Sales and Customer Management System (SCMS)  
**Version:** 1.1 (final revision)  
**Preparation date:** December 2026  
**Status:** Final for scope approval  
**Course:** Event-Driven Programming – Department of Software Engineering

### Revision history

| Version | Date | Description |
| --- | --- | --- |
| 1.0 | Dec 2026 | Initial Mini SRS generated. |
| 1.1 | Dec 2026 | Final revision: document control, technology/payment scope, assumptions, traceability. |

## A. General Objective

SCMS is a web-based sales and customer management system for a single-branch Ethiopian retail shop. It digitizes product, stock, customer, sales, purchase, and payment operations that are currently tracked on paper, giving staff accurate real-time stock levels and reliable financial records in Ethiopian Birr (ETB).

## B. Specific Objectives

- To authenticate users and enforce role-based access for Administrator, Manager, Cashier, and Inventory Staff.
- To manage products, categories, customers, and suppliers with validated, unique identifiers.
- To process sales and payments end to end while decreasing stock accurately and transactionally.
- To record purchases and receiving so that stock increases and supplier/cost history is preserved.
- To track all stock movements and prevent negative stock through transactional updates and constraints.
- To generate sales, stock, and payment reports for decision-making and audit.

## C. System Scope

### System description

SCMS is a layered full-stack web application (React frontend, ASP.NET Core Web API, PostgreSQL database on Supabase) used inside a single retail shop. Staff access it through a browser on desktop devices. All monetary values are stored in ETB with decimal precision. The system replaces manual paper-based sales and stock tracking. Single branch only; no multi-branch or multi-tenant support in initial scope.

### Technology and payment scope

- Backend: ASP.NET Core 8 Web API.
- Frontend: React + Vite + JavaScript.
- ORM: Entity Framework Core 8.
- Database: Supabase PostgreSQL (instructor-approved in place of SQL Server).
- Authentication: JWT with role-based authorization.
- Payment methods supported as recorded methods: Cash, Bank Transfer, Telebirr, Chapa.
- Telebirr and Chapa are recorded manually in this scope; live payment gateway integration is not claimed unless implemented.
- Currency: Ethiopian Birr (ETB).
- Initial scope: single-branch retail business.

### User classes

- **Administrator** – Creates and manages employee accounts and roles; full access to all data and reports.
- **Manager** – Oversees sales, inventory, purchases, and reports; cannot manage user accounts.
- **Cashier** – Processes sales, payments, and receipts at checkout; limited product/customer view.
- **Inventory Staff** – Manages products, categories, stock adjustments, purchases, and receiving.

### In-scope functions

- User authentication (login, logout, change own password) and role-based authorization.
- Employee account management by Administrator (create, update, deactivate, reactivate).
- Product category and product management (create, update, deactivate, search/filter).
- Customer management (create, update, deactivate, view purchase history).
- Supplier management (create, update, deactivate).
- Sales and checkout: draft sale, line items, totals, payments, completion, cancellation with reversal.
- Purchase orders and receiving workflow with stock increase.
- Inventory tracking: current stock, stock movements, adjustments, reversal, low-stock flags, reconciliation.
- Payments: Cash, Bank Transfer, Telebirr, Chapa with status and reference tracking.
- Reporting: daily sales, stock levels, payment summary, dashboard.
- Audit logging of create/update/cancel actions with actor, action, entity, and timestamp.
- Customer relationship features: feedback, follow-ups, loyalty discounts, customer activity.

### Out-of-scope functions

- Multi-branch or multi-tenant operation.
- Multi-currency support (only ETB).
- Offline mode.
- Native mobile applications.
- External payment gateway API integration (Telebirr/Chapa recorded manually first).
- Advanced accounting, tax/VAT engine, and general ledger.
- Custom permission groups (single role per user only).

### Assumptions and constraints

- Single branch, single currency (ETB), English UI.
- One role per user.
- Telebirr/Chapa recorded manually first; API integration future.
- No offline mode and no native mobile app in initial scope.
- Tax/VAT handling not specified; assumed out of scope.
- Database: Supabase PostgreSQL (instructor-approved).
- Secrets provided via configuration/user-secrets; never committed.

## D. User Stories with Acceptance Criteria

Each story is written as: As a [user role], I want [goal], so that [benefit]. Acceptance criteria are testable statements in Given/When/Then form.

### US-01

As an Administrator, I want to create employee accounts with role assignment, so that staff can access the system with appropriate permissions.

1. Given valid user data and an Administrator token, when creating a user, then the account is created with a hashed password and assigned role.
2. Given a non-Administrator token, when attempting to create a user, then the system returns 403.
3. Given a duplicate username, when creating a user, then the system rejects the request with a validation error.

Priority: High

### US-02

As an Administrator, I want to deactivate and reactivate employee accounts, so that former staff cannot access the system.

1. Given an active user, when deactivated, then IsActive is false and login is rejected.
2. Given a deactivated user, when reactivated, then login succeeds.
3. Given a non-Administrator, when attempting deactivation, then the system returns 403.

Priority: High

### US-03

As a user, I want to log in with username and password, so that I can access role-appropriate features.

1. Given valid credentials, when logging in, then a JWT containing the role claim is issued.
2. Given invalid credentials, when logging in, then the system returns 401 and no token.
3. Given a deactivated user, when logging in, then access is denied.

Priority: High

### US-04

As a user, I want to change my own password, so that I can keep my account secure.

1. Given the correct current password, when changing password, then the new password is hashed and login with it succeeds.
2. Given an incorrect current password, when changing password, then the request is rejected.

Priority: Medium

### US-05

As an Inventory Staff, I want to create product categories, so that products can be organized.

1. Given a unique category name, when created, then the category is saved.
2. Given a duplicate category name, when created, then the system rejects the request.

Priority: Medium

### US-06

As an Inventory Staff, I want to create products with SKU, name, category, unit, cost and selling price, and initial stock, so that items can be sold.

1. Given a unique SKU and valid prices, when created, then the product is saved with the provided stock.
2. Given a duplicate SKU, when created, then the system rejects the request.
3. Given a negative price or negative stock, when created, then a validation error is returned.

Priority: High

### US-07

As an Inventory Staff, I want to update product details and prices, so that the catalog stays accurate.

1. Given valid updates, when saved, then the changes are persisted.
2. Given invalid price values, when saving, then a validation error is returned.

Priority: Medium

### US-08

As a Manager, I want to deactivate a product, so that it cannot be sold but remains in history.

1. Given an active product, when deactivated, then it is excluded from sale item selection.
2. Given a deactivated product, when attempting to add it to a sale, then the system rejects the action.

Priority: Medium

### US-09

As an authorized user, I want to search and filter products by name, SKU, or category, so that I can find items quickly.

1. Given a search query, when searching, then matching products are returned.
2. Given no matches, when searching, then an empty list is returned without error.

Priority: Medium

### US-10

As a Cashier, I want to create customer records, so that sales can be linked to customers.

1. Given a required name, when creating a customer, then the record is saved.
2. Given a duplicate phone number, when creating a customer, then the system flags or rejects the duplicate.

Priority: High

### US-11

As a user, I want to view a customer's purchase history, so that past transactions are visible.

1. Given a customer with sales, when viewing history, then the list of sales is displayed.
2. Given a customer with no sales, when viewing history, then an empty state is shown.

Priority: Medium

### US-12

As a Cashier, I want to create a draft sale, so that I can start a checkout.

1. Given an authenticated Cashier, when creating a sale, then a draft sale with status Draft and responsible employee is created.
2. Given an unauthorized role, when creating a sale, then the system returns 403.

Priority: High

### US-13

As a Cashier, I want to add line items to a draft sale, so that I can build the basket.

1. Given an active product with sufficient stock, when adding an item, then the line total is calculated and the sale total is updated.
2. Given a quantity of zero or less, or insufficient stock, when adding an item, then the request is rejected and no partial change persists.
3. Given a deactivated product, when adding it, then the system rejects the action.

Priority: High

### US-14

As a Cashier, I want to update or remove line items in a draft sale, so that I can correct the basket.

1. Given a draft sale, when updating a quantity, then totals are recalculated.
2. Given a draft sale, when removing an item, then totals are recalculated.

Priority: Medium

### US-15

As a Cashier, I want to apply one or more payments to a sale, so that I can record how the customer paid.

1. Given a valid payment method and amount, when applied, then the payment is recorded with its status.
2. Given an invalid payment method, when applied, then the request is rejected.
3. Given a non-cash payment method, when applied, then a reference/transaction id can be stored.

Priority: High

### US-16

As a Cashier, I want to complete a sale only if payment covers the total and stock is sufficient, so that no invalid sale is finalized.

1. Given sufficient payment and stock, when completing, then status becomes Completed, stock decreases, and stock movements are created.
2. Given insufficient payment, when completing, then the request is rejected and no stock change occurs.
3. Given insufficient stock, when completing, then the transaction is rolled back with no partial changes.

Priority: High

### US-17

As a Manager, I want to cancel a completed sale with a reversal and stock restoration, so that errors can be corrected.

1. Given a completed sale, when cancelled with a reason, then status becomes Cancelled and a reversal stock movement restores stock.
2. Given an already cancelled sale, when cancelling again, then the request is rejected.
3. Given a Cashier role, when attempting cancellation, then the system returns 403.

Priority: Medium

### US-18

As a Cashier, I want to view sale details and a receipt, so that I can provide proof to the customer.

1. Given a completed sale, when viewing, then items, totals, and payments are displayed.
2. Given a draft sale, when viewing, then the current basket is displayed.

Priority: Medium

### US-19

As an Inventory Staff, I want to create a purchase order with a supplier and items, so that incoming stock can be tracked.

1. Given a supplier and at least one item, when created, then the purchase is saved.
2. Given no items, when creating a purchase, then the request is rejected.

Priority: High

### US-20

As an Inventory Staff, I want to receive purchased items, so that stock increases.

1. Given a purchase order, when receiving quantities, then stock increases and status becomes Received.
2. Given a received quantity greater than ordered, when receiving, then the request is rejected.
3. Given a receiving action, when completed, then a stock movement is created.

Priority: High

### US-21

As a user, I want to view purchase history, so that incoming stock can be audited.

1. Given date or supplier filters, when viewing, then matching purchases are listed.
2. Given no results, when viewing, then an empty state is shown.

Priority: Medium

### US-22

As an Inventory Staff, I want to record stock adjustments with a reason, so that discrepancies are tracked.

1. Given a valid adjustment, when recorded, then stock is updated and a movement with reason is created.
2. Given an adjustment causing negative stock, when recorded, then the request is rejected.
3. Given a missing reason, when recording, then a validation error is returned.

Priority: Medium

### US-23

As a user, I want to view stock movement history and current stock, so that inventory is transparent.

1. Given a product, when viewing movements, then history with actor and timestamp is listed.
2. Given stock below the low-stock threshold, when viewing, then the product is flagged.

Priority: Medium

### US-24

As a Manager, I want to reconcile stock against physical counts, so that records match reality.

1. Given a reconciliation request, when submitted, then differences are recorded as adjustments.
2. Given an unauthorized role, when reconciling, then the system returns 403.

Priority: Medium

### US-25

As a Manager, I want to view a daily sales report, so that I can monitor performance.

1. Given a date range, when viewing, then totals, count, and payment-method breakdown are displayed.
2. Given an unauthorized role, when viewing, then the system returns 403.

Priority: Medium

### US-26

As a Manager, I want to view a current stock level report, so that I can identify low stock.

1. Given a request, when viewing, then the product stock list is displayed.
2. Given an unauthorized role, when viewing, then the system returns 403.

Priority: Medium

### US-27

As a Manager, I want to view a payment summary report, so that I can reconcile payments.

1. Given a date range, when viewing, then aggregates by method and status are displayed.
2. Given an unauthorized role, when viewing, then the system returns 403.

Priority: Medium

### US-28

As an Administrator, I want to view audit logs, so that I can track system actions.

1. Given filters, when viewing, then entries with actor, action, entity, and timestamp are displayed.
2. Given a non-authorized role, when viewing, then access is restricted.

Priority: Low

### US-29

As a Cashier, I want to record customer feedback, so that customer issues are tracked.

1. Given feedback details, when submitted, then a feedback record linked to the customer is created.
2. Given missing required fields, when submitting, then a validation error is returned.

Priority: Low

### US-30

As a Manager, I want to manage follow-ups on customer feedback, so that issues are resolved.

1. Given a feedback item, when creating a follow-up, then it is assigned with status.
2. Given a completed follow-up, when updating status, then the change is persisted.

Priority: Low

### US-31

As a Manager, I want to apply loyalty discounts, so that repeat customers are rewarded.

1. Given an eligible customer, when applying a discount, then the sale total reflects the discount.
2. Given an invalid discount value, when applying, then the request is rejected.

Priority: Low

## E. Overall Context Diagram

Level-0 context diagram: the whole system is shown as one central process with its external entities and the data flows exchanged in both directions. External entities: Administrator, Manager, Cashier, Inventory Staff, Customer, Supplier. Data flows are labelled in both directions (e.g., user account details/role assignments, sale & payment data/receipts, product & stock data/stock levels, customer details/purchase requests, delivery confirmations/purchase orders). No external integrations beyond approved scope are introduced. The rendered diagram is in `docs/mini-srs.pdf`.

## Appendix A – Requirements Implementation Traceability

Statuses reflect current implementation evidence (Implemented / Partial / Planned). Requirements are retained even where implementation is partial.

| Story ID | Requirement | Priority | Implementation Status |
| --- | --- | --- | --- |
| US-01 | Create employee accounts with role assignment | High | Implemented |
| US-02 | Deactivate/reactivate employee accounts | High | Implemented |
| US-03 | Login with username and password | High | Implemented |
| US-04 | Change own password | Medium | Implemented |
| US-05 | Create product categories | Medium | Partial (API restricts create to Admin/Manager; requirement allows Inventory Staff) |
| US-06 | Create products with initial stock | High | Partial (product created; opening stock recorded separately via inventory) |
| US-07 | Update product details/prices | Medium | Partial (update implemented; Inventory Staff not permitted by API) |
| US-08 | Deactivate product | Medium | Implemented |
| US-09 | Search/filter products | Medium | Implemented |
| US-10 | Create customer records | High | Partial (customer created; phone uniqueness not enforced on create) |
| US-11 | View customer purchase history | Medium | Implemented |
| US-12 | Create draft sale | High | Implemented |
| US-13 | Add line items to draft sale | High | Partial (item added; no stock availability check at add time) |
| US-14 | Update/remove line items | Medium | Partial (remove implemented; update quantity not implemented) |
| US-15 | Apply payments to a sale | High | Implemented |
| US-16 | Complete sale with payment/stock validation | High | Implemented |
| US-17 | Cancel completed sale with reversal | Medium | Implemented |
| US-18 | View sale details and receipt | Medium | Implemented |
| US-19 | Create purchase order | High | Implemented |
| US-20 | Receive purchased items | High | Implemented |
| US-21 | View purchase history | Medium | Implemented |
| US-22 | Record stock adjustments | Medium | Implemented |
| US-23 | View stock movement history/current stock | Medium | Implemented |
| US-24 | Reconcile stock | Medium | Implemented |
| US-25 | Daily sales report | Medium | Implemented |
| US-26 | Current stock level report | Medium | Implemented |
| US-27 | Payment summary report | Medium | Implemented |
| US-28 | View audit logs | Low | Implemented |
| US-29 | Record customer feedback | Low | Implemented |
| US-30 | Manage follow-ups | Low | Partial (create allowed for Cashier; approved requirement is Manager-focused) |
| US-31 | Apply loyalty discounts | Low | Implemented |