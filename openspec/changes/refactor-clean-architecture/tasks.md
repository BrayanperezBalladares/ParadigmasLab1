# Tasks: Refactor LibraryService to Clean Architecture

## Review Workload Forecast

| Field | Value |
|---|---|
| Estimated changed lines | 1,000â€“1,600 |
| 400-line budget risk | High |
| Chained PRs recommended | Yes |
| Suggested split | Foundation â†’ Application â†’ Infrastructure â†’ Api/parity |
| Delivery strategy | ask-on-risk |
| Chain strategy | pending |

Decision needed before apply: Yes
Chained PRs recommended: Yes
Chain strategy: pending
400-line budget risk: High

### Suggested Work Units

| Unit | Goal | Likely PR | Focused test command | Runtime harness | Rollback boundary |
|---|---|---|---|---|---|
| 1 | Characterization, project graph, Domain | PR 1 | `dotnet test HackerRank1.Architecture.Tests` | N/A: structural code only | New test/Domain projects and solution references |
| 2 | Application contracts and use cases | PR 2 | `dotnet test HackerRank1.Application.Tests` | N/A: fake repositories | Application projects/tests |
| 3 | EF repositories and migration move | PR 3 | `dotnet test HackerRank1.Infrastructure.Tests` | SQLite repository/model tests | Infrastructure projects/tests; no DB update |
| 4 | Api host, parity, cleanup | PR 4 | `dotnet test HackerRank1.sln` | `dotnet run --project HackerRank1.Api` plus Swagger | Api/test moves; old host retained until green |

## Phase 0: Baseline Characterization

- [x] 0.1 Run `dotnet build HackerRank1.sln`, `dotnet test HackerRank1.sln`, and current route/auth smoke checks; record pre-existing failures in apply-progress, especially tests for absent POST Books/DELETE Library routes.
- [ ] 0.2 RED: add current route, verb, status, JSON, JWT, CORS, and Development Swagger characterization cases under `LibraryService.Integration.Test/`; do not invent missing endpoints.

## Phase 1: Project and Domain Boundaries

- [x] 1.1 RED: create `HackerRank1.Architecture.Tests/ArchitectureTests.cs` proving the reference graph, Domain independence, and controllers without EF/context dependencies.
- [x] 1.2 GREEN: create four `.csproj` files, update `HackerRank1.sln`, and add only Domain â† Application â† Infrastructure/Api references.
- [x] 1.3 GREEN: extract `HackerRank1.Domain/Entities/{Library,Book}.cs`; preserve properties and relationship without framework attributes.
- [x] 1.4 REFACTOR: normalize root namespaces and confirm architecture tests pass.

## Phase 2: Application

- [x] 2.1 RED: create `HackerRank1.Application.Tests/` with fake-repository tests for success, not-found, DTO shape, and manual mapping scenarios.
- [x] 2.2 GREEN: add `Application/Interfaces/{ILibraryService,IBookService,ILibraryRepository,IBookRepository}.cs`, `Common/ServiceResult.cs`, DTOs, mapping, and cancellation-aware services.
- [x] 2.3 GREEN: add `HackerRank1.Application/DependencyInjection.cs`; make tests pass without EF references.
- [x] 2.4 REFACTOR: remove duplicated mapping and enforce persistence-independent signatures.

## Phase 3: Infrastructure

- [x] 3.1 RED: create `HackerRank1.Infrastructure.Tests/` SQLite tests for async repositories, relationships, table names, cascade behavior, and index metadata using EF Core 8 packages.
- [x] 3.2 GREEN: create `Infrastructure/Data/LibraryContext.cs`, fluent mappings, repositories, and `DependencyInjection.cs` with pooled Npgsql context.
- [x] 3.3 GREEN: move `Migrations/*`; preserve `20260528004745_InitialCreate`, update context/type namespaces in designer/snapshot, and configure `MigrationsAssembly("HackerRank1.Infrastructure")`.
- [x] 3.4 REFACTOR: verify repository cancellation and remove EF code from Application.

## Phase 4: Api Composition and Parity

- [ ] 4.1 RED: update integration references to Api/Infrastructure/Domain and add not-found, login 401/200, protected Books, serialization, and Swagger checks.
- [x] 4.2 GREEN: move `Program.cs`, `Startup.cs`, controllers, auth/helper/config types, launch settings, and safe appsettings into `HackerRank1.Api/`; register Application and Infrastructure.
- [x] 4.3 GREEN: make controllers use DTO services/results only while preserving current routes/status codes; source JWT/connection secrets externally.
- [x] 4.4 REFACTOR: remove legacy `HackerRank1/` files only after parity tests pass.

## Phase 5: Verification

- [x] 5.1 Run `dotnet format HackerRank1.sln`, then `dotnet build HackerRank1.sln` and `dotnet test HackerRank1.sln`.
- [x] 5.2 Run EF `migrations list` and `has-pending-model-changes` with Infrastructure project/Api startup; confirm InitialCreate remains and existing Supabase update is a no-op.
- [x] 5.3 Scan tracked files/logs/docs for Supabase/JWT secret values and verify ignored/external configuration.
- [ ] 5.4 Manually test Swagger, Libraries routes, authorized Books GET, `/login`, JSON/status parity, and Supabase reads/writes; record evidence.