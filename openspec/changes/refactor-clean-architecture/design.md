# Design: Refactor LibraryService to Clean Architecture

## Technical Approach

The verified host is .NET 8 with Startup-based DI. Today controllers call services, services query `LibraryContext`, and `Library`/`Book` are declared inside the context file. Exposed behavior is Libraries GET/GET-by-id/POST/PUT, authorized nested Books GET, and `/login`; Swagger is Development-only and startup calls `Database.Migrate()`. Refactor these responsibilities into four projects without changing routes, payloads, status codes, auth, or schema.

```text
HackerRank1.Domain                 (no project references)
        ↑
HackerRank1.Application           → Domain
        ↑                 ↑
HackerRank1.Infrastructure        → Application + Domain
HackerRank1.Api                   → Application + Infrastructure
Tests                             → Api + Infrastructure + Domain
```

## Architecture Decisions

| Decision | Choice | Alternative | Rationale |
|---|---|---|---|
| Project boundaries | Four projects with the graph above | Folders in one project | Compiler-enforced boundaries distinguish Clean Architecture from N-Layer. |
| Contracts | Repository interfaces and use-case services in Application | EF-aware services | Application remains persistence-independent. |
| Mapping | Application DTOs plus explicit mapping methods | AutoMapper/domain serialization | Preserves JSON intentionally without adding a dependency. |
| Persistence | Context, fluent mappings, repositories, migrations in Infrastructure | Leave migrations in Api | Keeps EF isolated while preserving migration identity. |

## Data Flow

```text
HTTP → Api controller → Application service → repository interface
                                      ↓                 ↓
                                     DTO ← Domain ← Infrastructure/EF → Supabase
```

Api translates `ServiceResult<T>` (`Success`, `NotFound`, `Invalid`) to existing responses. Application maps Domain ↔ DTO; repositories return Domain objects. Controllers never reference EF or persistence entities.

## File and Namespace Move Matrix

| Current | Target | Action |
|---|---|---|
| `HackerRank1/Data/LibraryContext.cs` | `HackerRank1.Infrastructure/Data/LibraryContext.cs` | Move context; extract entities. |
| same file: `Library`, `Book` | `HackerRank1.Domain/Entities/{Library,Book}.cs` | Move to `HackerRank1.Domain.Entities`; add inverse collection without schema change. |
| `Services/LibraryService.cs` | `HackerRank1.Application/Interfaces/{ILibraryService,ILibraryRepository}.cs`, `Services/LibraryService.cs`, `HackerRank1.Infrastructure/Repositories/LibraryRepository.cs` | Split contract/use case/EF. |
| `Services/BookService.cs` | `HackerRank1.Application/Interfaces/{IBookService,IBookRepository}.cs`, `Services/BookService.cs`, `HackerRank1.Infrastructure/Repositories/BookRepository.cs` | Split contract/use case/EF. |
| `DTO/{LibraryForm,BookForm}.cs` | `HackerRank1.Application/DTOs/{LibraryDto,BookDto,LibraryRequest,BookRequest}.cs` | Move shapes; preserve JSON names. |
| `Controllers/*Controller.cs` | `HackerRank1.Api/Controllers/` | Move; replace entity/EF access with services. |
| `Program.cs`, `Startup.cs` | `HackerRank1.Api/` | Move host and composition root. |
| `DTO/User.cs`, `Entities/JwtSettings.cs`, `Helpers/TokenGenerator.cs`, `Services/AuthenticationService.cs` | corresponding `HackerRank1.Api/` folders | Move unchanged auth behavior. |
| `Properties/launchSettings.json`, `appsettings.json` | `HackerRank1.Api/` | Move non-secret host configuration. |
| `Migrations/*` | `HackerRank1.Infrastructure/Migrations/` | Move with metadata preservation. |
| none | `HackerRank1.Application/Common/ServiceResult.cs`, `Mapping/*`, `DependencyInjection.cs` | Add results, manual mapping, service registration. |
| none | `HackerRank1.Infrastructure/DependencyInjection.cs` | Add repository/context registration. |
| `HackerRank1/HackerRank1.csproj` | four new `.csproj` files | Replace and redistribute packages. |
| `HackerRank1.sln` | same | Register four projects and references. |
| `LibraryService.Integration.Test/*` | same | Update namespaces/references only; retain scenarios. |

Root namespaces SHALL match project names: `HackerRank1.Domain`, `.Application`, `.Infrastructure`, and `.Api`.

## Interfaces and Contracts

- `ILibraryRepository`: query optional IDs, find by ID, add, update; async with `CancellationToken`.
- `IBookRepository`: query by library/optional IDs; async with cancellation.
- `ILibraryService`/`IBookService`: preserve current use cases and return DTOs or `ServiceResult<T>`.
- `LibraryDto`, `BookDto`, request DTOs: retain current property names/types. Static mapping methods perform all conversions.
- Domain entities contain state/navigation only; EF constraints live in `LibraryContext.OnModelCreating`.

## DI Composition Root

Application registration binds use-case services. Infrastructure registration binds repositories and pooled `LibraryContext`; Api `Startup` invokes both, then preserves JWT, CORS, controllers, Swagger, and middleware ordering. Only Api reads configuration.

## Migration Preservation

Keep migration ID `20260528004745_InitialCreate` and `[Migration]` metadata unchanged. Update migration designer/snapshot `DbContext` reference, namespaces, and CLR type-name strings to new types; do not regenerate migration operations. Fluent mappings explicitly retain `Libraries`, `Books`, required columns, PKs, `FK_Books_Libraries_LibraryId`, cascade delete, and `IX_Books_LibraryId`. Configure Npgsql with `MigrationsAssembly("HackerRank1.Infrastructure")`. Verify with `migrations list` and `has-pending-model-changes`; an existing Supabase database update must be a no-op.

## Testing and Security

| Layer | Verification |
|---|---|
| Unit | Application services with fake repositories; result and mapping parity. |
| Integration | Existing WebApplicationFactory/SQLite scenarios and auth outcomes. |
| Manual | Swagger routes, payloads, status codes, JWT, and Supabase reads/writes. |
| Structural | Project graph, forbidden references, build, credential scan, migration checks. |

No secrets enter tracked files, logs, fixtures, or docs. Connection strings remain external/ignored.

## Threat Matrix

N/A — no routing, shell, subprocess, VCS/PR automation, executable classification, or process-integration boundary changes.

## Rollback

Revert code/project moves as one reviewed change. Because no migration is added or applied, the original project reconnects to the unchanged database and migration history.

## Open Questions

- Existing integration tests reference POST Books and DELETE Library endpoints absent from current controllers. Baseline characterization must distinguish pre-existing failures from refactor regressions; this design does not add endpoints.