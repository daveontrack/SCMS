# 11 – Security Standards

## 1. Password Security

- Never store plaintext passwords.
- Use a strong hashing algorithm (BCrypt or Argon2) with appropriate work factor.
- Enforce minimum password length and complexity (policy to be finalized).
- Passwords verified server-side only.
- No password in logs or responses.

## 2. JWT Authentication

- Issue JWT on successful login with expiration (e.g., 1-8 hours).
- Sign tokens with a secret key stored in environment/config (never in source).
- Validate signature, issuer, audience, and expiration on every request.
- Token contains user id and role claims.
- Refresh tokens optional (future).

## 3. Role-Based Authorization (RBAC)

- Roles: Administrator, Manager, Cashier, Inventory Staff.
- Enforce authorization on server for every protected endpoint.
- Frontend visibility is convenience only.

## 4. Server-Side Validation

- Validate all inputs on the server (required fields, ranges, formats, uniqueness).
- Reject invalid requests with 400 and clear messages.
- Prevent SQL injection via parameterized queries/EF Core (no raw string concatenation).
- Prevent over-posting by using DTOs.

## 5. Secret Management

- Store secrets in environment variables or secure config files excluded from git.
- Never commit secrets; use `.env.example` for templates.
- Never expose DB credentials or secret keys to React.
- Rotate secrets if leaked.

## 6. Database Transaction Integrity

- Wrap multi-step operations (sale completion, purchase receiving, cancellation, adjustments) in DB transactions.
- All-or-nothing; rollback on failure.
- Use constraints to prevent invalid states (negative stock, duplicate SKU).

## 7. Auditability

- Record actor, action, entity, timestamp for key operations.
- Do not silently delete financial records; use status changes + reversals.
- Retain audit logs.

## 8. Backup Requirements

- Use Supabase managed backups.
- Document restore procedure (future).
- Test restore periodically (future).
- Export critical data backups (future).

## 9. Transport Security

- HTTPS in production.
- HSTS recommended.
- CORS configured to allow only frontend origin.

## 10. Logging

- Structured logging.
- Do not log secrets, passwords, or full payment card data (not applicable; no card data stored).
- Log errors without sensitive details.

## 11. Dependency & Vulnerability Management

- Keep dependencies updated; review advisories (future).
- Use least privilege for DB user.

## 12. Assumptions

- No payment card data stored (payments are Cash/Transfer/Telebirr/Chapa references).
- Telebirr/Chapa API integration future; credentials not yet available.
