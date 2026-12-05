# 04 – Non-Functional Requirements

## 1. Purpose

Non-functional requirements (NFR) define quality attributes: performance, security, usability, reliability, maintainability, and scalability. Each has a unique ID (NFR-xxx).

## 2. Performance

- **NFR-001** API response time for common read operations should be under 500 ms under normal load.
  - AC: Measured via tests; documented.
- **NFR-002** Sale completion (including stock update) should complete within 2 seconds.
  - AC: Transactional operation completes within target.
- **NFR-003** The system shall handle at least 20 concurrent users (single branch).
  - AC: Load test scenario passes.

## 3. Security

- **NFR-010** Passwords shall never be stored in plaintext; use a strong hashing algorithm (e.g., BCrypt/Argon2).
- **NFR-011** Authentication shall use JWT with expiration and signature validation.
- **NFR-012** Authorization shall be role-based (RBAC) on the server side.
- **NFR-013** All inputs shall be validated server-side.
- **NFR-014** Secrets (DB credentials, JWT key) shall not be exposed to the frontend or committed to source.
- **NFR-015** HTTPS shall be used in production.
- **NFR-016** Sensitive data shall not be logged.

## 4. Reliability & Data Integrity

- **NFR-020** Sale + stock updates shall be transactional (all-or-nothing).
- **NFR-021** The system shall prevent negative stock under concurrency (use DB constraints/transactions).
- **NFR-022** Backups shall be available (Supabase managed backups + documented restore).
- **NFR-023** The system shall not silently delete financial records.

## 5. Usability

- **NFR-030** UI shall be intuitive for non-technical retail staff.
- **NFR-031** Common tasks (sale, payment) shall be completable in few steps.
- **NFR-032** Error messages shall be clear and user-friendly.
- **NFR-033** Initial language: English.

## 6. Maintainability

- **NFR-040** Code shall follow consistent naming and project structure.
- **NFR-041** API shall be versioned (e.g., /api/v1).
- **NFR-042** Configuration shall be environment-based.
- **NFR-043** Logging shall be structured.

## 7. Scalability (Within Scope)

- **NFR-050** Architecture shall support single-branch scale; no multi-branch/microservices.
- **NFR-051** Database design shall allow future additions without breaking existing data.

## 8. Compatibility

- **NFR-060** Frontend shall run on modern browsers (Chrome, Edge, Firefox).
- **NFR-061** Backend shall run on Windows dev and Linux-friendly deployment (future).

## 9. Testability

- **NFR-070** Business logic shall be unit-testable.
- **NFR-071** API endpoints shall be integration-testable.

## 10. Assumptions

- No offline mode initially.
- No multi-currency.
- Basic reporting only.
