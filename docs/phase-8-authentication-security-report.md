# SCMS Phase 8.3 – Authentication & JWT Security Hardening Report

## Administrator seeding changes
- Removed hardcoded default password fallback.
- `SeedAdmin:Password` is now required; missing value throws clear error.
- Idempotent: existing administrator is not overwritten.
- Passwords are BCrypt-hashed; plaintext never stored or logged.

## JWT configuration validation
- Minimum 32 UTF-8 bytes enforced for HS256 signing key.
- Missing/weak key rejected at startup.
- Issuer and audience validated and non-empty.
- ExpiresHours validated (positive, <= 720).
- Clock skew set to 1 minute.
- Development fallback removed; key must be provided via user-secrets/env.

## Password policy
- Minimum 12 characters, requires upper, lower, and digit.
- Applied to user creation and password change.
- Existing accounts unaffected until next change.

## Token invalidation strategy
- Added `TokenVersion` column to Users (additive migration `AddUserTokenVersion`).
- Token version included in JWT as `token_version` claim.
- OnTokenValidated compares claim to current user's `TokenVersion`; mismatch rejects token.
- Password change increments `TokenVersion`, invalidating prior tokens.
- Other users' tokens remain valid.

## Configuration requirements
- Development: .NET User Secrets (`Jwt:Key`, `SeedAdmin:Password`).
- Production: environment variables (`Jwt__Key`, `SeedAdmin__Password`).
- No secrets committed to appsettings.

## Migration details
- Migration: `AddUserTokenVersion` (20261205190338).
- Adds `TokenVersion` int column, default 0, to Users. Down drops column.
- Applied to configured Supabase database.

## Automated test results
- Build: 0 errors, 0 warnings.
- Tests: 116 passed, 0 failed, 0 skipped.
- New tests: invalid JWT rejected, weak password rejection, token invalidation on password change.

## PostgreSQL verification
- Migration applied successfully to Supabase.
- Login smoke test passed.

## Remaining security limitations
- No login rate limiting (Phase 8.4).
- No token revocation list beyond versioning.
- Old tokens remain valid until expiry if password unchanged.
- No forced password change on first login.