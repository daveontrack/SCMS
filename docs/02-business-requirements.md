# 02 – Business Requirements

## 1. Purpose

This document captures the business requirements, objectives, and business rules for SCMS. Each requirement has a unique ID and acceptance criteria.

## 2. Business Objectives

| ID | Objective |
| --- | --- |
| BO-001 | Replace manual paper-based sales and stock tracking with a digital system. |
| BO-002 | Provide accurate, real-time stock levels to prevent overselling. |
| BO-003 | Record every sale, purchase, and payment for accountability. |
| BO-004 | Support multiple payment methods used in Ethiopia. |
| BO-005 | Provide basic sales and inventory reports for decision making. |
| BO-006 | Enforce role-based access so staff only perform allowed actions. |
| BO-007 | Maintain an audit trail for financial transactions. |

## 3. Business Requirements

### BR-001 – Product Management
The system shall allow authorized staff to create, view, update, and deactivate products with SKU, name, category, unit price, and cost price.
**Acceptance Criteria:**
- Product SKU is unique.
- Prices are stored with decimal precision.
- Deactivated products cannot be sold but remain in history.

### BR-002 – Customer Management
The system shall allow staff to create and maintain customer records (name, phone, optional details) for sales tracking.
**Acceptance Criteria:**
- Duplicate phone numbers are flagged.
- Customer history of purchases is viewable.

### BR-003 – Sales Processing
The system shall allow a Cashier to create a sale with one or more line items, apply payment, and finalize the sale.
**Acceptance Criteria:**
- Stock decreases on completed sale.
- Sale cannot be completed without valid payment.
- Receipt/summary is produced.

### BR-004 – Purchase Receiving
The system shall allow recording of purchases from suppliers and increasing stock upon receiving.
**Acceptance Criteria:**
- Received quantity increases product stock.
- Purchase records supplier, date, items, costs.

### BR-005 – Inventory Tracking
The system shall maintain current stock quantities and prevent negative stock.
**Acceptance Criteria:**
- Stock never goes below zero.
- Stock movements are recorded (sale, purchase, adjustment, reversal).

### BR-006 – Payment Handling
The system shall record payments by Cash, Bank Transfer, Telebirr, or Chapa.
**Acceptance Criteria:**
- Each completed sale has at least one valid payment record.
- Payment amount and method are stored.
- Payment status is tracked (Pending/Completed/Failed) where applicable.

### BR-007 – User & Role Management
The system shall allow the Administrator to create, update, deactivate employee accounts and assign roles.
**Acceptance Criteria:**
- Only Administrator can manage users.
- Passwords stored hashed.
- Deactivated users cannot log in.

### BR-008 – Reporting
The system shall provide basic reports: daily sales, stock levels, payment summary.
**Acceptance Criteria:**
- Reports reflect recorded transactions.
- Access restricted by role.

### BR-009 – Auditability
The system shall record who performed each transaction and when.
**Acceptance Criteria:**
- Every sale/purchase/payment stores responsible employee id and timestamp.
- Historical records are not silently deleted.

### BR-010 – Data Integrity
The system shall keep sale and stock updates consistent via transactions.
**Acceptance Criteria:**
- If any part of a sale fails, no partial stock change persists.
- Cancellations create reversal records.

## 4. Business Rules

1. Product SKU must be unique within the business.
2. Financial values must use decimal precision.
3. Product stock cannot become negative.
4. Completed sales must have valid payment records.
5. Received purchases increase stock.
6. Completed sales decrease stock.
7. Cancelled transactions require appropriate reversal records.
8. Historical financial transactions must not be silently deleted.
9. Every transaction must record its responsible employee.
10. Database updates affecting a sale and its stock movements must be transactional.
11. Never store plaintext passwords.
12. Never expose database credentials or secret keys in React.

## 5. Confirmed Decisions vs Assumptions

**Confirmed:**
- Single branch, single currency (ETB), English UI.
- Four roles: Administrator, Manager, Cashier, Inventory Staff.
- Four payment methods.

**Assumptions (to confirm later):**
- Telebirr/Chapa are recorded manually first; API integration later.
- No multi-branch.
- No offline support initially.
- Tax/VAT handling not specified; assumed out of scope for Phase 1.

## 6. Test Scenarios (Business)

- TS-BR-001: Create product with duplicate SKU → rejected.
- TS-BR-002: Sale with 2 items reduces stock by correct quantities.
- TS-BR-003: Attempt sale exceeding stock → rejected, no partial changes.
- TS-BR-004: Complete sale without payment → rejected.
- TS-BR-005: Cancelled sale creates reversal and restores stock.
- TS-BR-006: Deactivated user cannot log in.
