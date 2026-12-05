# SCMS – Sales & Customer Management System

## Overview
SCMS is a full-stack business management system for sales, inventory, purchases, payments, receipts, reports, and CRM.

## Stack
- Backend: ASP.NET Core 8, EF Core, Supabase PostgreSQL
- Frontend: React + Vite + Tailwind CSS
- Auth: JWT with roles
- Currency: ETB

## Roles
- Administrator
- Manager
- Cashier
- InventoryStaff

## Main modules
- Auth & users
- Categories/products
- Customers/suppliers
- Inventory & stock movements
- Purchases & receiving
- Sales/POS, payments, receipts
- Sales history & cancellations
- Reports & dashboard
- CRM: feedback, follow-ups, loyalty, customer activity

## Database
20 main entities (see AppDbContext).

## Running
- Backend: dotnet run in backend/SCMS.Api
- Frontend: npm run dev in frontend

## Workflows by role

### Administrator
1. Login at /login.
2. Manage users, products, categories, suppliers, customers.
3. View inventory, purchases, sales, reports, CRM.
4. Logout.

### Manager
1. Login.
2. Manage master data and inventory.
3. View reports and CRM.
4. Logout.

### Cashier
1. Login.
2. Use POS, record sales/payments.
3. View customers and feedback.
4. Logout.

### InventoryStaff
1. Login.
2. Manage inventory adjustments and movements.
3. View products.
4. Logout.

## Testing
- Backend: dotnet test
- Frontend: npm test, npm run build