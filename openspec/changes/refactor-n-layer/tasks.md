# Tasks: Refactor LibraryService to N-Layer Architecture

## Review Workload Forecast

| Field | Value |
|---|---|
| Estimated changed lines | 900–1,300 |
| 400-line budget risk | High |
| Chained PRs recommended | Yes |
| Suggested split | Foundation → Core → API |
| Delivery strategy | ask-on-risk |
| Chain strategy | pending |

Decision needed before apply: Yes
Chained PRs recommended: Yes
Chain strategy: pending
400-line budget risk: High

### Suggested Work Units

| Unit | Goal | Likely PR | Focused test command | Runtime harness | Rollback boundary |
|---|---|---|---|---|---|
| 1 | Baseline, graph, entities | PR 1 | `dotnet test LibraryService.Architecture.Tests` | `dotnet build HackerRank1.sln` | New projects/solution entries |
| 2 | Persistence and services | PR 2 | `dotnet test LibraryService.Unit.Tests` | `dotnet ef migrations list --project LibraryService.DataAccess --startup-project LibraryService.Api` | DataAccess/BusinessLogic |
| 3 | API move and parity | PR 3 | `dotnet test HackerRank1.sln` | Run Api; exercise Swagger | Api/tests/old-project removal |

## Phase 1: Baseline and Project Foundation

- [x] 1.1 Capture routes, verbs, DTO JSON, statuses, auth/JWT/CORS/Swagger settings, migration list, and test results without reading secrets.
- [x] 1.2 RED: create `LibraryService.Architecture.Tests/` checks requiring four .NET 8 projects, the specified acyclic reference graph, framework-free Entities, and EF-free BusinessLogic; confirm failure.
- [x] 1.3 GREEN: create each named project `.csproj`; update `HackerRank1.sln` references until structural tests pass.
- [x] 1.4 REFACTOR: deduplicate metadata without changing packages or references.

## Phase 2: Entities and Persistence

- [x] 2.1 RED: add `LibraryService.Unit.Tests/DataAccess/` tests for schema metadata, async CRUD, and not-found results; confirm failure.
- [x] 2.2 GREEN: create `LibraryService.Entities/Library.cs`, `Book.cs`; move context to `LibraryService.DataAccess/Data/LibraryContext.cs` with explicit fluent mappings.
- [x] 2.3 GREEN: create BusinessLogic `Interfaces/ILibraryRepository.cs`, `IBookRepository.cs` and DataAccess repository implementations using awaited EF APIs.
- [x] 2.4 GREEN: move `HackerRank1/Migrations/*` to DataAccess; preserve `InitialCreate` ID/Up/Down and update context/snapshot CLR references only.
- [x] 2.5 REFACTOR: remove annotations/EF dependencies from Entities and make repository contracts consistent without changing behavior.

## Phase 3: BusinessLogic and Api

- [x] 3.1 RED: test repository-only service orchestration and API parity for routes, DTOs, statuses, `/login`, authorization, missing resources, and Swagger; confirm failure.
- [x] 3.2 GREEN: split `HackerRank1/Services/*` into BusinessLogic `Interfaces/` and `Services/`; preserve use cases and implement manual entity/DTO mapping.
- [x] 3.3 GREEN: move host/controllers/DTO/auth/config paths from `HackerRank1/` into Api; register services, repositories, context/migration assembly, JWT, CORS, and Swagger.
- [x] 3.4 GREEN: update `LibraryService.Integration.Test/`, solution, and `.gitignore`; remove `HackerRank1/` only after parity passes.
- [x] 3.5 REFACTOR: eliminate controller EF access, duplicate mapping, dead namespaces, and unused references while keeping tests green.

## Phase 4: Verification

- [ ] 4.1 Run `dotnet format HackerRank1.sln --verify-no-changes`, `dotnet build HackerRank1.sln`, and `dotnet test HackerRank1.sln`.
- [ ] 4.2 List migrations; require an empty temporary comparison migration, remove it, and NEVER run `database update`.
- [ ] 4.3 Inspect references and diff; secret-scan files and confirm development settings remain ignored.
- [ ] 4.4 With external local configuration, manually test login, libraries, books, authorization failures, missing resources, and Swagger against the baseline.