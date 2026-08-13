# Proposal: Refactor LibraryService to N-Layer Architecture

## Intent

Separate the Web API into N-Layer projects for distinct HTTP, business, persistence, and domain responsibilities. Preserve .NET 8/EF Core 8, Supabase, and the public API.

## Scope

### In Scope
- Create `LibraryService.Api`, `LibraryService.BusinessLogic`, `LibraryService.DataAccess`, and `LibraryService.Entities` with acyclic references.
- Move controllers/auth/Swagger composition to Api; use-case services to BusinessLogic; `LibraryContext`, repositories, EF configuration, and migrations to DataAccess; `Library` and `Book` to Entities.
- Add repository abstractions, asynchronous persistence, DTO boundaries, and manual mapping where required.
- Preserve routes, status codes, authentication, CORS, Swagger, Supabase behavior, database identifiers, relationships, and `InitialCreate` identity.
- Update test references and namespaces.

### Out of Scope
- New endpoints, business capabilities, database features, mapping libraries, credential changes, or unrelated cleanup.
- Recreating, renaming, dropping, or automatically migrating Supabase objects.

## Capabilities

### New Capabilities
- `n-layer-architecture`: Internal layer boundaries, dependency direction, API parity, and migration-preservation requirements.

### Modified Capabilities
None; external behavior remains unchanged.

## Approach

Add projects incrementally and move code by responsibility. Use inward-facing abstractions without cycles. Keep EF and migrations in DataAccess. Explicit mappings retain schema identifiers. Inspect metadata before database updates; reject non-empty migrations.

## Affected Areas

| Area | Impact | Description |
|---|---|---|
| `HackerRank1.sln` | Modified | Register layer projects and tests. |
| `HackerRank1/` | Moved/Removed | Redistribute existing source. |
| `LibraryService.Api/` | New | Host, controllers, DTOs, auth, Swagger, DI. |
| `LibraryService.BusinessLogic/` | New | Services and contracts. |
| `LibraryService.DataAccess/` | New | DbContext, repositories, mappings, migrations. |
| `LibraryService.Entities/` | New | Framework-independent domain models. |
| `LibraryService.Integration.Test/` | Modified | Update references and namespaces. |

## Risks

| Risk | Likelihood | Mitigation |
|---|---|---|
| Namespace moves appear as schema changes | High | Pin mappings; inspect migration list/diff; never apply destructive SQL. |
| API contract drift | Medium | Retain routes and verify integration tests plus Swagger. |
| Dependency cycles | Medium | Enforce the planned reference graph and solution build. |
| Credential exposure | Low | Never read, copy, log, or commit development secrets. |

## Rollback Plan

Revert the refactor commits to restore the monolith. Apply no database migration. Delete any generated migration and retain the original `InitialCreate` files and history row.

## Dependencies

- Existing .NET 8 restore, external Supabase configuration, and current PostgreSQL schema.

## Success Criteria

- [ ] Four projects compile with acyclic references and .NET 8/EF Core 8.
- [ ] Integration tests pass and Swagger exposes unchanged endpoints/status behavior.
- [ ] `dotnet ef migrations list` retains `20260528004745_InitialCreate`; no schema migration is required.
- [ ] No credentials or unrelated changes enter the diff.