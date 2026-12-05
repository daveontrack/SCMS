# SCMS Phase 8.4 – Authorization and API Security Hardening Report

## Authorization changes
- Category/Supplier/Product create/update/deactivate restricted to Administrator and Manager.
- Inventory movements restricted to Administrator, Manager, InventoryStaff.
- Supplier read remains available to InventoryStaff for purchase workflows.
- Stock view remains available to all authenticated roles.

## Rate limiting
- Fixed-window limiter on `/api/auth/login`: 5 requests/minute in production, high limit in Testing.
- Rejection status 429.

## Global exception handling
- Middleware catches unhandled exceptions and returns ProblemDetails JSON.
- No stack traces in response.

## Security headers
- X-Content-Type-Options: nosniff
- X-Frame-Options: DENY
- Referrer-Policy: no-referrer
- X-XSS-Protection: 0

## Tests
- Build: 0 errors, 0 warnings.
- Tests: 117 passed, 0 failed, 0 skipped.
- New tests: security headers present.

## Limitations
- No CORS hardening beyond existing config.
- No request size limits beyond defaults.