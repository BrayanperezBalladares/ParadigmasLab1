# Design: Refactor LibraryService to N-Layer Architecture

## Technical Approach

Replace the `HackerRank1` web assembly with four .NET 8 projects while preserving controller contracts and the EF Core 8 model. Current flow is `Controller -> LibrariesService/BooksService -> LibraryContext -> PostgreSQL`; `Startup` registers services, JWT, CORS, Swagger, pooled Npgsql context, and startup migration. The target inserts repository boundaries without rewriting behavior.

## Architecture Decisions

| Decision | Choice | Rejected | Rationale |
|---|---|---|---|
| Project graph | Api references BusinessLogic, DataAccess, Entities; BusinessLogic references Entities; DataAccess references BusinessLogic and Entities | BusinessLogic referencing DataAccess | Repository contracts remain inward of implementations and the graph stays acyclic. |
| Domain model | Plain `Library` and `Book` in Entities; EF mapping in DataAccess | Data annotations/domain EF packages | Keeps entities independent while retaining schema through fluent configuration. |
| API boundary | Request/response DTOs and manual mapping in Api | Exposing entities; AutoMapper | Preserves JSON deliberately without another dependency. |
| Hosting | Retain `Program`/`Startup` pattern and middleware order | Minimal-host rewrite | Lowest-risk path for auth, CORS, Swagger, and startup behavior. |

## Project Reference Graph and Data Flow

```text
LibraryService.Api ------> LibraryService.BusinessLogic ------> LibraryService.Entities
       |                              ^
       +------> LibraryService.DataAccess --------------------> LibraryService.Entities
                         |
                         +---- implements BusinessLogic repository contracts

HTTP -> Controller -> Application service -> Repository -> LibraryContext -> Supabase
             DTO <-> manual mapping <-> entity
```

Api is the only composition root. BusinessLogic never references DataAccess or EF Core. Entities has no project or framework dependency.

## File Move Matrix

| Current | Target | Action |
|---|---|---|
| `HackerRank1/Program.cs`, `Startup.cs`, `appsettings.json`, `Properties/` | `LibraryService.Api/` | Move; preserve host and settings behavior. |
| `HackerRank1/Controllers/` | `LibraryService.Api/Controllers/` | Move; replace entity input/output with compatible DTO mapping. |
| `HackerRank1/DTO/` | `LibraryService.Api/DTOs/` | Move request/response types; keep serialized names/shapes. |
| `HackerRank1/Helpers/TokenGenerator.cs`, `Entities/JwtSettings.cs` | `LibraryService.Api/Auth/` | Move JWT infrastructure/configuration. |
| `HackerRank1/Services/*.cs` | `LibraryService.BusinessLogic/Interfaces/`, `Services/` | Split contracts/implementations; remove DbContext access. |
| `HackerRank1/Data/LibraryContext.cs` entities | `LibraryService.Entities/Library.cs`, `Book.cs` | Extract plain models. |
| `HackerRank1/Data/LibraryContext.cs` context | `LibraryService.DataAccess/Data/LibraryContext.cs` | Move context and add fluent mappings. |
| `HackerRank1/Migrations/` | `LibraryService.DataAccess/Migrations/` | Move historical migration and snapshot carefully. |
| — | `LibraryService.DataAccess/Repositories/` | Create repository implementations. |
| `HackerRank1/HackerRank1.csproj` | four new `.csproj` files | Replace after all source moves compile. |
| `HackerRank1.sln` | same path | Register four projects; update test reference. |
| `LibraryService.Integration.Test/*.cs*` | same paths | Update Api/DataAccess/Entities references and namespaces. |
| `.gitignore` | same path | Ignore `LibraryService.Api/appsettings.Development.json`; retain old rule. |

## Interfaces and Mapping Contracts

`ILibraryRepository` supplies async list/find/add/update/delete operations; `IBookRepository` supplies async library-scoped list/find/add/update/delete operations. `ILibrariesService` and `IBooksService` retain equivalent async use cases but depend only on those interfaces. Repository methods accept `CancellationToken` where propagation does not alter public behavior.

Api DTOs retain current casing and fields (`Library`: id/name/location; `Book`: id/name/category/libraryId; login/token shapes). Controllers map explicitly, preserve existing route templates and authorization attributes, and translate missing resources to the baseline status.

`Startup.ConfigureServices` registers services, repositories, and `LibraryContext`. `UseNpgsql` sets `MigrationsAssembly("LibraryService.DataAccess")`; authentication, CORS, Swagger, and middleware order remain unchanged.

## Migration Preservation

Keep migration ID `20260528004745_InitialCreate` and namespace `HackerRank1.Migrations` if practical; assembly, not namespace, controls discovery. Update its designer/snapshot `LibraryContext` import after the move and update snapshot entity CLR names to the Entities namespace. Fluent mapping MUST explicitly retain `Libraries`, `Books`, all existing column/key/index names, required `LibraryId`, and cascade delete. Do not edit `Up`/`Down`. Validate `dotnet ef migrations list`; scaffold a temporary comparison migration only locally and accept only an empty diff, then remove it. Never run `database update` as part of the refactor.

## Testing Strategy

| Layer | Verification |
|---|---|
| Unit | RED tests for service orchestration, repository use, mapping, and not-found outcomes. |
| Integration | Update `WebApplicationFactory` setup; run existing route/status assertions with SQLite. |
| Structural | Build solution; inspect references/packages; ensure controllers contain no EF calls. |
| Database/API | List migrations; compare empty model diff; manually exercise login, libraries, books, auth failures, not-found cases, and Swagger. |

## Security, Threat Matrix, and Rollback

Never read or copy the ignored development connection string. Secret-scan the diff; no credential values enter logs or artifacts. Threat matrix: N/A—no routing engine, shell/subprocess integration, VCS automation, or executable classification is introduced.

Rollback by reverting source/project changes and restoring the original solution entry. Because no database update is allowed, no data rollback is required. Remove any temporary migration before delivery.

## Open Questions

None.