# 10 – Frontend Design Overview

## 1. Technology

- React (SPA).
- HTTP client (fetch/axios) for REST API.
- State management: React Context or lightweight store (decision in Phase 2).
- Styling: CSS modules / Tailwind (decision in Phase 2).
- Routing: React Router.

## 2. Proposed Folder Structure (Future, Not Generated)

```
frontend/
├── public/
├── src/
│   ├── api/            # API client functions
│   ├── components/     # Reusable UI components
│   ├── pages/          # Route pages
│   ├── features/       # Feature modules (sales, inventory, etc.)
│   ├── hooks/          # Custom hooks
│   ├── context/        # Auth/global state
│   ├── utils/          # Helpers
│   ├── routes/         # Route definitions
│   ├── styles/         # Global styles
│   └── App.jsx
├── package.json
└── ...
```

## 3. Navigation (By Role)

- Login page.
- Dashboard (role-based widgets).
- Products & Categories (Inventory Staff/Manager/Admin).
- Customers (Cashier/Manager/Admin).
- Sales / Checkout (Cashier/Manager/Admin).
- Purchases (Manager/Admin/Inventory Staff).
- Inventory / Stock (Inventory Staff/Manager/Admin).
- Reports (Manager/Admin).
- Users (Admin).
- Audit Logs (Admin/Manager).

## 4. Key Workflows in UI

- Checkout: product search → cart → payment → complete → receipt.
- Product management: list → create/edit → deactivate.
- Inventory adjustment: select product → quantity + reason → submit.
- Purchase receiving: create purchase → receive → stock updated.

## 5. UI/UX Requirements

- Simple, clean, modern interface.
- Large touch-friendly buttons for checkout.
- Clear error/validation messages.
- Loading and empty states.
- Role-based menu visibility (not security).
- Responsive for desktop; tablet-friendly checkout.
- Currency displayed as ETB with 2 decimals.

## 6. Security in Frontend

- Store JWT in memory or secure storage (decision in Phase 2); avoid XSS risks.
- Never store secrets or DB credentials.
- Never perform authorization decisions solely on client.
- Send token via Authorization header.
- Handle 401/403 by redirecting to login.

## 7. Assumptions

- No offline mode initially.
- English only.
- No mobile native app.
