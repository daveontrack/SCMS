# Frontend Shared Architecture Readiness Report

## Current structure
- components: common/layout only.
- lib/hooks empty.

## Existing shared
- AuthContext, formatETB, roles, api.

## Missing
- UI components, custom hooks for queries, formatters.

## Recommended
- components/ui, hooks/useAuth, lib/api, etc.

## Priorities
- Extract API client already exists.
- Add hooks for pagination/filtering.

## Risks
- Refactor may break tests; incremental approach.