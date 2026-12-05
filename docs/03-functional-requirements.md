# 03 – Functional Requirements

## 1. Introduction

Functional requirements describe what the system must do. Each requirement has a unique ID (FR-xxx), a description, acceptance criteria, and test scenarios.

## 2. Authentication & User Management

- **FR-001** The system shall allow a user to log in with username/email and password.
  - AC: Valid credentials return JWT; invalid credentials return error; deactivated users cannot log in.
  - TS: Login with correct/incorrect credentials; login as deactivated user.
- **FR-002** The system shall allow Administrator to create employee accounts with role assignment.
  - AC: Only Administrator can create users; password is hashed before storage.
  - TS: Admin creates user; non-admin attempt rejected.
- **FR-003** The system shall allow Administrator to update, deactivate, and reactivate user accounts.
  - AC: Deactivated user cannot authenticate.
  - TS: Deactivate user then attempt login.
- **FR-004** The system shall allow a user to change their own password (with current password verification).
  - AC: Current password verified; new password hashed.
  - TS: Change password and re-login.
- **FR-005** The system shall enforce logout/token invalidation on the client (token removal); server tokens expire by configured lifetime.
  - AC: Expired token rejected by API.

## 3. Product & Category Management

- **FR-010** The system shall allow authorized roles to create product categories.
  - AC: Category name required; duplicate names prevented within scope.
- **FR-011** The system shall allow authorized roles to create products with SKU, name, category, unit, cost price, selling price, and initial stock.
  - AC: SKU unique; prices decimal; stock non-negative.
- **FR-012** The system shall allow authorized roles to update product details and prices.
  - AC: Updated values persisted; history of changes optional/future.
- **FR-013** The system shall allow deactivating a product (soft delete) so it cannot be sold but history remains.
  - AC: Deactivated product excluded from sale item selection.
- **FR-014** The system shall allow searching/filtering products by name, SKU, category.
  - AC: Results match query; empty result handled.
- **FR-015** The system shall track current stock quantity per product.
  - AC: Stock reflects all movements.

## 4. Customer Management

- **FR-020** The system shall allow creating customer records (name, phone, optional address/notes).
  - AC: Name required; phone unique-ish (flag duplicates).
- **FR-021** The system shall allow updating and deactivating customers.
  - AC: Deactivated customer cannot be selected for new sale (or flagged).
- **FR-022** The system shall allow viewing customer purchase history.
  - AC: Lists sales linked to customer.

## 5. Sales & Checkout

- **FR-030** The system shall allow a Cashier to start a new sale (draft).
  - AC: Sale created with status Draft and responsible employee.
- **FR-031** The system shall allow adding line items (product, quantity, unit price) to a draft sale.
  - AC: Quantity > 0; product active; stock sufficient check.
- **FR-032** The system shall allow removing/updating line items in a draft sale.
  - AC: Totals recalculated.
- **FR-033** The system shall calculate line totals and sale total using decimal precision.
  - AC: No floating point errors.
- **FR-034** The system shall allow applying one or more payments to a sale.
  - AC: Payment method and amount recorded.
- **FR-035** The system shall allow completing a sale only if payment total covers sale total and stock is sufficient.
  - AC: On completion, stock decreases; sale status Completed; payment validated.
- **FR-036** The system shall allow cancelling a completed sale with a reversal record and stock restoration.
  - AC: Status Cancelled; reversal stock movement created; original not deleted.
- **FR-037** The system shall allow viewing sale details and receipt/summary.
  - AC: Sale with items and payments displayed.

## 6. Purchases & Receiving

- **FR-040** The system shall allow creating a purchase order/receipt record with supplier, date, items.
  - AC: Supplier and at least one item required.
- **FR-041** The system shall allow receiving purchased items, increasing stock.
  - AC: Stock increases by received quantity; purchase status Received.
- **FR-042** The system shall allow viewing purchase history.
  - AC: List/filter by date/supplier.

## 7. Inventory & Stock Movements

- **FR-050** The system shall record stock movements for sale, purchase, adjustment, and reversal.
  - AC: Each movement has product, quantity, type, reference, employee, timestamp.
- **FR-051** The system shall allow authorized roles to perform stock adjustments (with reason).
  - AC: Adjustment recorded; stock updated; reason required.
- **FR-052** The system shall prevent stock from going negative.
  - AC: Operation rejected if resulting stock < 0.

## 8. Payments

- **FR-060** The system shall support payment methods: Cash, Bank Transfer, Telebirr, Chapa.
  - AC: Method stored; invalid method rejected.
- **FR-061** The system shall track payment status (Pending, Completed, Failed) where applicable.
  - AC: Status transitions recorded.
- **FR-062** The system shall allow recording payment reference/transaction id for non-cash methods.
  - AC: Reference stored (optional for cash).

## 9. Reporting

- **FR-070** The system shall provide daily sales report (total sales, count, by payment method).
  - AC: Aggregates completed sales for date range.
- **FR-071** The system shall provide current stock level report.
  - AC: Lists products with current stock.
- **FR-072** The system shall provide payment summary report.
  - AC: Aggregates payments by method/status.
- **FR-073** Report access shall be restricted by role.
  - AC: Unauthorized role gets 403.

## 10. Audit & Logging

- **FR-080** The system shall record an audit entry for create/update/cancel of sales, purchases, products, users.
  - AC: Actor, action, entity, timestamp stored.
- **FR-081** The system shall not allow deletion of historical financial transactions; only cancellation with reversal.
  - AC: Delete endpoints absent or rejected for completed financial records.

## 11. Configuration

- **FR-090** The system shall load configuration (connection string, JWT settings) from environment/secure config, not hardcoded.
  - AC: No secrets in source code.
