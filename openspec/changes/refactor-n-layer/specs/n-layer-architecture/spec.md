# N-Layer Architecture Specification

## Purpose

Define structural and compatibility requirements for separating LibraryService without changing behavior or the Supabase schema.

## Requirements

### Requirement: Explicit Layer Projects

The solution MUST contain .NET 8 projects named `LibraryService.Api`, `LibraryService.BusinessLogic`, `LibraryService.DataAccess`, and `LibraryService.Entities`.

#### Scenario: Solution structure is built
- GIVEN the refactored solution
- WHEN its project inventory and target frameworks are inspected
- THEN all four projects exist and target .NET 8
- AND the solution builds without circular-reference errors

### Requirement: Inward and Acyclic Dependencies

References MUST be acyclic. Entities MUST NOT reference ASP.NET Core or EF Core; Api MUST compose dependencies; BusinessLogic MUST NOT reference `LibraryContext`; persistence implementations MUST remain in DataAccess.

#### Scenario: Dependency graph is inspected
- GIVEN all project references and package references
- WHEN dependency direction is evaluated
- THEN no cycle exists
- AND Entities has no web or persistence dependency
- AND BusinessLogic has no direct DbContext dependency

### Requirement: Presentation Separation

Controllers MUST only accept and validate HTTP input, invoke services, map DTOs, and return responses. Controllers MUST NOT issue EF queries or contain persistence rules.

#### Scenario: Controller dependencies are inspected
- GIVEN every API controller
- WHEN its constructor dependencies and method bodies are examined
- THEN it depends on application abstractions rather than `LibraryContext`
- AND no EF query or `SaveChanges` call is present

### Requirement: Business and Repository Separation

BusinessLogic MUST implement Library and Book use cases against repository interfaces. DataAccess MUST implement them for `LibraryContext`.

#### Scenario: Use case executes
- GIVEN a Library or Book operation
- WHEN its application service coordinates the operation
- THEN persistence is invoked only through a repository abstraction
- AND domain-not-found outcomes remain distinguishable by the controller

### Requirement: Asynchronous Persistence

Database I/O MUST use asynchronous EF Core APIs and SHALL propagate through asynchronous service contracts.

#### Scenario: Database operation is reviewed
- GIVEN a repository read or write
- WHEN its execution path reaches EF Core
- THEN an asynchronous query or save API is awaited
- AND no synchronous database call replaces existing asynchronous behavior

### Requirement: API, Authentication, and Swagger Parity

The refactor MUST preserve baseline routes, verbs, payloads, status codes, authorization, JWT validation, CORS, and Swagger. This includes `/login`, `/api/libraries`, and `/api/libraries/{libraryId}/books`.

#### Scenario: Baseline contract is compared
- GIVEN an endpoint inventory and integration assertions captured before refactoring
- WHEN the refactored API is exercised with equivalent requests
- THEN routes, verbs, payloads, statuses, and authorization results match
- AND Swagger exposes the same operations in Development

#### Scenario: Missing resource is requested
- GIVEN a Library identifier that does not exist
- WHEN an existing endpoint operates on that resource
- THEN the API returns the same not-found response as the baseline

### Requirement: Credential Safety

The change MUST NOT add passwords, connection strings, tokens, or secrets to tracked files, artifacts, logs, or documentation. Runtime configuration MUST remain external or ignored.

#### Scenario: Change set is scanned
- GIVEN the complete refactor diff and generated output
- WHEN secret-bearing patterns and configuration files are inspected
- THEN no credential value is present
- AND `appsettings.Development.json` remains untracked

### Requirement: InitialCreate and Supabase Schema Preservation

The system MUST retain `20260528004745_InitialCreate`, the `Libraries` and `Books` tables, columns, primary key, `LibraryId` foreign key/index, and cascade delete. The refactor MUST NOT require create, drop, or rename operations.

#### Scenario: Migration metadata is verified
- GIVEN the refactored model and existing migration history
- WHEN migrations are listed and model differences are checked
- THEN `20260528004745_InitialCreate` remains discoverable
- AND no non-empty schema migration is required

#### Scenario: Existing Supabase database is used
- GIVEN a database where `InitialCreate` is recorded
- WHEN the refactored application starts and accesses Libraries and Books
- THEN it uses the existing objects without recreating, renaming, or deleting them