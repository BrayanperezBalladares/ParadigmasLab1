# Proposal: Refactor LibraryService to Vertical Slice Architecture

## Intent

Reorganize the existing API around implemented use cases so each request flow is easy to locate and change. This is a structural refactor: externally observable behavior and the verified .NET 8/EF Core 8 stack remain unchanged.

## Scope

### In Scope
- Keep one ASP.NET Core project organized by `Auth/Login`, `Libraries/GetAll`, `GetById`, `Create`, `Update`, and `Books/GetByLibrary`.
- Co-locate each endpoint, DTOs, orchestration, and manual mapping.
- Retain shared persistence, entities, JWT support, and startup registration under minimal `Common` areas.
- Preserve routes, status codes, authorization, Swagger, Supabase/Npgsql behavior, async EF operations, and `InitialCreate`.

### Out of Scope
- DELETE endpoints, book mutations, or other unimplemented behavior.
- New projects, packages, mapping libraries, schema changes, credential handling, or unrelated cleanup.
- Changing hard-coded authentication behavior.

## Capabilities

### New Capabilities
- `vertical-slice-architecture`: Internal slice cohesion, API parity, and migration preservation requirements.

### Modified Capabilities
None. This change only reorganizes implementation.

## Approach

Create feature folders with narrowly scoped handlers and thin HTTP adapters. Keep shared EF persistence under `Common/Persistence` and shared entities/security settings under `Common`. Register slices through dependency injection in `Startup.cs`. Move incrementally while preserving migration-compatible entity shape and metadata.

## Affected Areas

| Area | Impact | Description |
|------|--------|-------------|
| `HackerRank1/Features/Auth/Login/` | New | Login endpoint, DTOs, handler, token response. |
| `HackerRank1/Features/Libraries/{GetAll,GetById,Create,Update}/` | New | Implemented library slices and mappings. |
| `HackerRank1/Features/Books/GetByLibrary/` | New | Authorized book-query slice. |
| `HackerRank1/Common/` | New | Shared persistence, entities, and JWT support. |
| `HackerRank1/{Controllers,DTO,Services,Data,Entities,Helpers}` | Moved/Removed | Existing code moves without discarded behavior. |
| `HackerRank1/Startup.cs` | Modified | Register slices and preserved infrastructure. |
| `HackerRank1/Migrations/` | Preserved | Retain identifiers, schema, and snapshot semantics. |
| `LibraryService.Integration.Test/` | Modified | Update namespaces; retain endpoint assertions. |

## Risks

| Risk | Likelihood | Mitigation |
|------|------------|------------|
| EF detects schema changes | Medium | Preserve entity shape, keys, relationships, table names, migrations, and verify no pending migration. |
| HTTP contract drift | Medium | Characterize endpoints first; retain DTO shapes and status codes. |
| Authorization or DI regression | Low | Preserve middleware order; verify login, authorized books, and Swagger. |

## Rollback Plan

Revert the refactor commit(s). No migration is added or applied, so rollback restores folders and registrations without database rollback.

## Dependencies

- Existing .NET 8 SDK, EF Core/Npgsql 8.0.2 packages, and local secret configuration.

## Success Criteria

- [ ] Existing endpoints, payloads, status codes, authorization, and Swagger remain operational.
- [ ] `dotnet build`, `dotnet test`, and `dotnet ef migrations list` succeed.
- [ ] No new migration, schema change, or committed credential exists.