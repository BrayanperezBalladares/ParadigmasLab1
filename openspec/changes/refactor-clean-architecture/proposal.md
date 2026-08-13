# Proposal: Refactor LibraryService to Clean Architecture

## Intent

Separate HTTP, use-case, domain, and persistence responsibilities to eliminate controller-to-EF coupling. This behavior-preserving refactor uses the repository's actual .NET 8 and EF Core/Npgsql 8.0.2 stack.

## Scope

### In Scope
- Split the solution into `HackerRank1.Domain`, `HackerRank1.Application`, `HackerRank1.Infrastructure`, and `HackerRank1.Api` projects with inward dependency direction.
- Move `Library` and `Book` into Domain; define repository and service abstractions in Application; implement EF persistence in Infrastructure.
- Keep thin controllers, request/response DTOs, manual mapping, dependency injection, authentication, CORS, Swagger, and current endpoint/status-code behavior in Api.
- Preserve `LibraryContext`, `InitialCreate`, its snapshot, schema names, relationships, and Supabase/Npgsql behavior.
- Update solution and integration-test references while retaining existing tests.

### Out of Scope
- New endpoints, business capabilities, schema redesign, authentication changes, mapping libraries, credential changes, or unrelated cleanup.
- New migrations unless an unavoidable schema correction is separately approved.

## Capabilities

### New Capabilities
- `clean-architecture`: Internal dependency-boundary, API-parity, and migration-preservation requirements for the refactored solution. This capability governs implementation structure without adding external behavior.

### Modified Capabilities
None. Existing API requirements and behavior remain unchanged.

## Approach

Domain will have no framework dependencies. Application will depend only on Domain and own use-case/repository contracts and DTOs. Infrastructure will depend on Application and Domain, host EF persistence, and explicitly configure the existing schema. Api will orchestrate Application and wire Infrastructure. Persistence operations will be asynchronous where compatible.

## Affected Areas

| Area | Impact | Description |
|------|--------|-------------|
| `HackerRank1.Domain/` | New | Entities and domain contracts without ASP.NET/EF dependencies. |
| `HackerRank1.Application/` | New | DTOs, interfaces, services, and manual mapping. |
| `HackerRank1.Infrastructure/` | New | `LibraryContext`, repositories, EF configuration, and unchanged migration artifacts. |
| `HackerRank1.Api/` | New/Moved | Host, controllers, auth, Swagger, and composition root. |
| `HackerRank1.sln` | Modified | Register projects and dependency boundaries. |
| `LibraryService.Integration.Test/` | Modified | Reference the new host/domain locations without changing scenarios. |
| `HackerRank1/` | Removed/Moved | Relocate code after parity is proven. |

## Risks

| Risk | Likelihood | Mitigation |
|------|------------|------------|
| EF detects schema drift after moving entities/migrations | Medium | Preserve migration IDs/snapshot and explicit mappings; compare migration list and reject destructive SQL. |
| Endpoint serialization or status codes change | Medium | Keep DTO shapes/routes and run existing integration plus Swagger checks. |
| Dependency cycles or host startup regressions | Low | Enforce project-reference direction and composition-root-only infrastructure wiring. |

## Rollback Plan

Revert the refactor commit(s) to restore the original single project. Do not apply database changes; the existing Supabase schema and `__EFMigrationsHistory` remain valid throughout rollback.

## Dependencies

- Existing .NET 8 SDK-compatible tooling, Supabase connection supplied outside source control, and current integration-test infrastructure.

## Success Criteria

- [ ] Project references point inward without cycles, and controllers contain no EF queries or business rules.
- [ ] `dotnet build HackerRank1.sln` and `dotnet test HackerRank1.sln` succeed.
- [ ] `dotnet ef migrations list` retains `20260528004745_InitialCreate` and produces no schema recreation/rename/delete requirement.
- [ ] Manual Swagger checks confirm unchanged endpoints, responses, auth, and Supabase-backed behavior without exposing credentials.