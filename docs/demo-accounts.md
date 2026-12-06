# SCMS Demo Accounts

**Updated:** 6 December 2026  
**Environment:** Existing Supabase demo database, local API at `http://localhost:5000`.

## Purpose

These are dedicated accounts for the final demonstration. Existing test accounts are not used.

## Account index

| Role | Username | Full name | Password |
|---|---|---|---|
| Administrator | `demo.admin` | Demo Administrator | Stored in `.env.demo-accounts` (git-ignored) |
| Manager | `demo.manager` | Demo Manager | Stored in `.env.demo-accounts` (git-ignored) |
| Cashier | `demo.cashier` | Demo Cashier | Stored in `.env.demo-accounts` (git-ignored) |
| InventoryStaff | `demo.inventory` | Demo Inventory | Stored in `.env.demo-accounts` (git-ignored) |

## Why the passwords are not in this file

This file is tracked by git. Committing plaintext passwords would expose credentials in the repository and in any shared submission archive.

The generated passwords are stored locally in:

```text
.env.demo-accounts
```

That file is ignored by `.gitignore` through the `.env.*` rule. A local-only markdown copy with the full credential table is also available at:

```text
docs/demo-accounts.local.md
```

That file is ignored by the `docs/*.local.md` rule.

## Use at demo time

- Open `.env.demo-accounts` locally when you need the passwords.
- Do not paste the file contents into slides, chat, source code, or the final submission package.
- Use separate browser profiles for the four roles because `localStorage` is shared within one browser profile.
- After the demo, remove or rotate these demo passwords if the database is retained.

## Verification

- All four accounts were created through `POST /api/v1/users` as an Administrator.
- All four API logins returned HTTP 200.
- The Administrator account was also verified through the browser login form and dashboard.
