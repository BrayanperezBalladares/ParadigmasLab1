# Tasks: Refactor LibraryService to Vertical Slice Architecture

## Review Workload Forecast

| Field | Value |
|---|---|
| Estimated changed lines | 900-1,300 |
| 400-line budget risk | High |
| Chained PRs recommended | Yes |
| Suggested split | PR1 Common -> PR2 reads -> PR3 writes/cleanup |
| Delivery strategy | ask-on-risk |
| Chain strategy | pending |

Decision needed before apply: Yes
Chained PRs recommended: Yes
Chain strategy: pending
400-line budget risk: High

### Suggested Work Units

| Unit | Goal | Likely PR | Focused test command | Runtime harness | Rollback boundary |
|---|---|---|---|---|---|
| 1 | Tests and Common | PR1 | `dotnet test HackerRank1.sln --filter FullyQualifiedName~Architecture` | N/A: structural-only foundation | Revert tests and `Common/` moves |
| 2 | Login/library reads | PR2 | `dotnet test HackerRank1.sln --filter "Login|GetAll|GetById"` | `dotnet run --project HackerRank1/HackerRank1.csproj --environment Development`; exercise login and reads | Revert Auth/read slices and DI entries |
| 3 | Writes/books/cleanup | PR3 | `dotnet test HackerRank1.sln` | Run API; exercise Swagger and implemented routes | Revert write/book slices, cleanup, and final DI |

## Phase 1: RED Baseline and Shared Foundation

- [x] 1.1 RED — modify `LibraryService.Integration.Test/IntegrationTest.cs` to characterize every implemented route/status/JSON/auth behavior; replace stale successful DELETE/book-mutation expectations with unsupported-route assertions.
- [x] 1.2 RED — create `LibraryService.Integration.Test/ArchitectureTests.cs` using reflection to require slice namespaces, manual contracts, minimal Common code, and no cross-slice handler references; confirm it fails before moves.
- [x] 1.3 GREEN — split `HackerRank1/Data/LibraryContext.cs` into `Common/Persistence/{LibraryContext,Library,Book}.cs`, retaining `LibraryService.WebAPI.Data`; move `Entities/JwtSettings.cs` and `Helpers/TokenGenerator.cs` into `Common/Security/` and update references.
- [x] 1.4 REFACTOR — run focused tests/build; keep `HackerRank1/Migrations/*` byte-for-byte unchanged and remove no production behavior.

## Phase 2: Login and Library Reads

- [x] 2.1 RED — add parity tests for login, GetAll, GetById, missing library, DTO casing and manual projections.
- [x] 2.2 GREEN — create `Features/Auth/Login/{LoginController,LoginRequest,LoginResponse,LoginHandler,AuthenticatedUser}.cs` and `Features/Libraries/{GetAll,GetById}/` files exactly from `design.md`.
- [x] 2.3 GREEN — update `Startup.cs` scoped registrations; remove superseded Auth files and GET actions/services only after the focused suite passes.
- [x] 2.4 REFACTOR — remove coupling/duplication without sharing slice DTOs; rerun PR2 command and runtime routes.

## Phase 3: Library Writes and Book Query

- [x] 3.1 RED — add tests for Create `200`, Update `204/404` route/body-ID semantics, authorized books, missing-library empty list, DTOs, and unsupported mutations.
- [x] 3.2 GREEN — create `Features/Libraries/Create/*`, `Features/Libraries/Update/*`, and `Features/Books/GetByLibrary/*` exactly per `design.md`; map persistence models manually.
- [x] 3.3 GREEN — finalize `Startup.cs`; remove superseded `Controllers/`, `DTO/`, `Services/`, `Data/`, `Entities/`, and `Helpers/` files after all routes pass.
- [x] 3.4 REFACTOR — verify Common admission and no cross-slice handler/DTO dependencies; run full tests.

## Phase 4: Verification

- [x] 4.1 Run `dotnet format HackerRank1.sln --verify-no-changes`, `dotnet build HackerRank1.sln`, and `dotnet test HackerRank1.sln`.
- [x] 4.2 Run `dotnet ef migrations list` and `dotnet ef migrations has-pending-model-changes` with project/startup-project; require unchanged `InitialCreate` and no pending model change.
- [x] 4.3 Run a filename-only tracked-secret scan; inspect failures without printing values.
- [x] 4.4 Start Development API, verify Swagger/login/library/book scenarios manually, and record credential-free results.