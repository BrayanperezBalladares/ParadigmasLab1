# Design: Refactor LibraryService to Vertical Slice Architecture

## Technical Approach

Keep `HackerRank1.csproj` as the only application project. Replace horizontal Controllers/Services/DTO folders with six use-case folders. Each endpoint injects its own concrete handler; handlers use shared `LibraryContext` directly and map persistence models to slice-local records manually. No MediatR, repository layer, or mapping package is added.

## Verified Current State

`Program` starts `Startup`; `Startup` registers JWT, CORS, Swagger, `LibraryContext`, and three horizontal services. Controllers call services, which query EF directly. Current flows are:

| Route | Baseline |
|---|---|
| `POST /login` | Anonymous; `200 {token}` or `401`. |
| `GET /api/libraries` | `200` list. |
| `GET /api/libraries/{id}` | `200` or `404`. |
| `POST /api/libraries` | `200` with submitted library shape. |
| `PUT /api/libraries/{id}` | `204` or `404`; checks route ID, updates body ID. |
| `GET /api/libraries/{id}/books` | Authorized; `200` list, including empty/missing library. |

## Architecture Decisions

| Decision | Choice and rationale | Rejected |
|---|---|---|
| Project topology | One project minimizes migration/startup risk. | Multi-project Clean Architecture. |
| Dispatch | Concrete scoped handlers keep dependencies explicit without framework overhead. | MediatR and cross-slice service interfaces. |
| Persistence | Handlers use shared EF context; slices never call other handlers. | Repositories that only mirror `DbSet`. |
| Compatibility | Keep migration-facing namespace `LibraryService.WebAPI.Data` after physical moves. | Rewriting migration metadata for cosmetic namespaces. |

## Data Flow

`HTTP -> slice endpoint -> slice handler -> LibraryContext -> PostgreSQL`

Handlers return slice responses; endpoints translate not-found/unauthorized outcomes to the existing status codes.

## File Matrix

| Path | Action | Contents |
|---|---|---|
| `HackerRank1/Features/Auth/Login/` | Create | `LoginController.cs`, `LoginRequest.cs`, `LoginResponse.cs`, `LoginHandler.cs`, `AuthenticatedUser.cs`. |
| `HackerRank1/Features/Libraries/GetAll/` | Create | `GetAllLibrariesController.cs`, `GetAllLibrariesHandler.cs`, `LibraryResponse.cs`. |
| `HackerRank1/Features/Libraries/GetById/` | Create | `GetLibraryByIdController.cs`, `GetLibraryByIdHandler.cs`, `LibraryResponse.cs`. |
| `HackerRank1/Features/Libraries/Create/` | Create | `CreateLibraryController.cs`, `CreateLibraryHandler.cs`, `CreateLibraryRequest.cs`, `CreateLibraryResponse.cs`. |
| `HackerRank1/Features/Libraries/Update/` | Create | `UpdateLibraryController.cs`, `UpdateLibraryHandler.cs`, `UpdateLibraryRequest.cs`. |
| `HackerRank1/Features/Books/GetByLibrary/` | Create | `GetBooksByLibraryController.cs`, `GetBooksByLibraryHandler.cs`, `BookResponse.cs`. |
| `HackerRank1/Common/Persistence/` | Create | Split `LibraryContext.cs`, `Library.cs`, `Book.cs`; retain `LibraryService.WebAPI.Data` namespace. |
| `HackerRank1/Common/Security/` | Create | Move `JwtSettings.cs` and `TokenGenerator.cs`. |
| `HackerRank1/Startup.cs` | Modify | Replace horizontal-service registrations with six scoped handlers; preserve DbContext/JWT/CORS/Swagger middleware. |
| `HackerRank1/{Controllers,DTO,Services,Data,Entities,Helpers}/` | Remove after moves | Delete superseded files; do not retain placeholder DELETE/book mutations. |
| `HackerRank1/Migrations/*` | Unchanged | Preserve migration ID, designer, snapshot, namespaces, and schema metadata. |
| `LibraryService.Integration.Test/IntegrationTest.cs` | Modify | Update namespaces; replace stale DELETE/book-mutation expectations with implemented-route parity coverage. |

## Contracts and Mapping

JSON remains camel-case. Login request retains `id,email,password,role`; response is `token`. Library request/response records retain `id,name,location`. Book response retains `id,name,category,libraryId,library` with the existing null navigation value. Handlers project fields explicitly. Update intentionally preserves route-ID existence checking plus body-ID update semantics until separately specified.

## DI, Security, and Migration Preservation

Register all handlers with `AddScoped`; keep `JwtSettings` singleton and `AddDbContextPool`. Login remains anonymous; books remain `[Authorize]`. Secrets stay in ignored local configuration/secret providers.

Physical persistence moves retain CLR namespaces and entity shapes, so `InitialCreate`, designer, and snapshot compile unchanged. Tables `Libraries`/`Books`, keys, index, required columns, and cascade FK remain identical. No migration is generated or applied.

## Testing Strategy

Strict TDD starts with integration characterization for every implemented route/status/JSON contract, missing IDs, invalid login, protected books, and Development Swagger. Existing tests that expect placeholder DELETE/book mutations are corrected rather than making production code satisfy them. Add handler tests using SQLite in-memory where useful. Verify `dotnet build HackerRank1.sln`, `dotnet test HackerRank1.sln`, `dotnet ef migrations list`, `dotnet ef migrations has-pending-model-changes`, tracked-secret scan, and manual Swagger requests.

## Threat Matrix

| Boundary | Applicability | Reason |
|---|---|---|
| Documentation-like paths | N/A | No execution classification. |
| Git repository selection | N/A | No Git automation. |
| Commit state | N/A | No commit automation. |
| Push state | N/A | No push automation. |
| PR commands | N/A | No PR automation. |

HTTP routing is covered by RED parity tests above.

## Migration / Rollout

Implement slice-by-slice behind unchanged routes, normalize, verify one immutable candidate, then remove horizontal files. Roll back by reverting code; database rollback is unnecessary.

## Open Questions

None.