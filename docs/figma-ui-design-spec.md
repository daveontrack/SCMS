# SCMS UI Design Specification (Figma Handoff)

This document is the specification for the Figma design deliverable (Deliverable 3). It defines the design system, screen inventory, components, and flows so the team can build the Figma file and clickable prototype. A lightweight clickable HTML prototype is provided in `docs/ui-prototype/`.

## 1. Design Principles

- Simple, clean, modern interface for non-technical retail staff.
- Large touch-friendly buttons for checkout.
- Clear error and validation messages.
- Loading and empty states on every list.
- Role-based menu visibility (convenience only; security is server-side).
- Currency displayed as ETB with 2 decimals.
- English only; desktop-first (tablet-friendly checkout).

## 2. Design System

### 2.1 Color Palette (Approved SCMS Palette)

| Token | Hex | Usage |
| --- | --- | --- |
| Primary | #173D2A | Primary actions, active nav |
| Secondary | #2E7D32 | Secondary actions, hover |
| Success | #16A34A | Success/complete states |
| Warning | #D97706 | Low stock, pending |
| Danger | #DC2626 | Errors, cancel actions |
| Neutral 900 | #1F2937 | Body text |
| Neutral 500 | #6B7280 | Secondary text |
| Neutral 100 | #F7F9F6 | Background |
| Border | #E5E7EB | Borders |
| White | #FFFFFF | Surfaces |

### 2.2 Typography

- Font family: Inter (or system sans-serif fallback).
- H1: 24px / 700
- H2: 20px / 600
- H3: 16px / 600
- Body: 14px / 400
- Small: 12px / 400
- Monospace for SKUs/numbers: JetBrains Mono (optional).

### 2.3 Spacing and Layout

- Base spacing unit: 4px; common gaps 8/12/16/24/32px.
- Page max width: 1280px; content padding 24px.
- Card radius: 8px; button radius: 6px.
- Grid: 12 columns on desktop.

### 2.4 Core Components

- Button (Primary, Secondary, Danger, Ghost) with loading state.
- Input, Select, Textarea, Checkbox, Radio.
- Table with header, row hover, empty state, pagination.
- Card, Modal/Dialog, Toast/Alert.
- Badge (status: Draft, Completed, Cancelled, Pending, Failed).
- Sidebar navigation, Header with user menu.
- Empty state block, Skeleton/Loading spinner.

## 3. Screen Inventory (traceable to user stories)

| Screen | Route | Roles | User stories |
| --- | --- | --- | --- |
| Login | /login | All | US-03 |
| Dashboard | /app | All | US-25 (widgets) |
| Users Management | /app/users | Admin | US-01, US-02 |
| Products | /app/products | Admin, Manager | US-06, US-07, US-08, US-09 |
| Categories | /app/categories | Admin, Manager | US-05 |
| Customers | /app/customers | Admin, Manager, Cashier | US-10, US-11 |
| Customer Insights | /app/customers/:id/insights | Admin, Manager, Cashier | US-11 |
| Customer Activity Timeline | /app/customers/:id/activity | Admin, Manager, Cashier | US-29 |
| Customer Loyalty | /app/customers/:id/loyalty | Admin, Manager, Cashier | US-31 |
| Customer Feedback | /app/feedback | Admin, Manager, Cashier | US-29 |
| Follow-ups | /app/followups | Admin, Manager, Cashier (assigned) | US-30 |
| Suppliers | /app/suppliers | Admin, Manager, Inventory | (scope) |
| Sales / Checkout | /app/sales | Admin, Manager, Cashier | US-12..US-18 |
| Sales History | /app/sales/history | Admin, Manager, Cashier | US-17, US-18 |
| Inventory | /app/inventory | Admin, Manager, Inventory, Cashier (view) | US-22, US-23, US-24 |
| Purchases | /app/purchases | Admin, Manager, Inventory | US-19, US-20, US-21 |
| New Purchase | /app/purchases/new | Admin, Manager, Inventory | US-19, US-20 |
| Purchase Details | /app/purchases/:id | Admin, Manager, Inventory | US-21 |
| Reports | /app/reports | Admin, Manager | US-25, US-26, US-27 |
| Discounts | /app/discounts | Admin, Manager (manage); Cashier (view/apply) | US-31 |
| Master Data | /app/master-data | Admin, Manager | (scope) |
| Unauthorized | /unauthorized | All | (auth) |
| Not Found | * | All | (auth) |

## 4. Key Flows

### 4.1 Checkout Flow (US-12..US-16)
Product search → add to cart → optional customer → apply payment(s) → complete → receipt modal.

### 4.2 Product Management (US-05..US-09)
List → search/filter → create/edit modal → deactivate confirmation.

### 4.3 Purchase Receiving (US-19..US-21)
Create purchase → add items → receive → stock updated → history.

### 4.4 Inventory Adjustment (US-22..US-24)
Select product → enter quantity + reason → submit → movement recorded.

## 5. States

- Loading: spinner + "Loading...".
- Empty: icon + message + optional action button.
- Error: red alert with retry.
- Success: green toast.

## 6. Figma Build Checklist

- [ ] Create Figma file with view access for instructor.
- [ ] Create styles (colors, text, effects) and components.
- [ ] Create frames for all screens in Section 3.
- [ ] Add empty/error/loading states.
- [ ] Link frames into clickable prototype for main flows (Section 4).
- [ ] Name frames by user story IDs (e.g., "US-12 Sales Checkout").
- [ ] Share view link and record it in final submission documents.

## 7. Prototype

A lightweight clickable HTML prototype is available in `docs/ui-prototype/`. It mirrors the navigation and main screens but is not a substitute for the Figma deliverable.