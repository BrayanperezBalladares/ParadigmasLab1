# Clean Architecture Specification

## Purpose

Define structural and compatibility requirements for a behavior-preserving LibraryService refactor.

## Requirements

### Requirement: Independent Domain

Domain MUST contain `Library`, `Book`, and their relationship, without depending on ASP.NET Core, EF Core, Infrastructure, or Api.

#### Scenario: Domain dependency inspection
- GIVEN the refactored solution
- WHEN project references and Domain source imports are inspected
- THEN Domain has no framework, persistence, Infrastructure, or Api dependency
- AND the Library-to-Books relationship remains

### Requirement: Inward Dependency Graph

The solution MUST enforce inward boundaries without circular references. Api MAY reference Infrastructure only for composition.

#### Scenario: Solution builds without cycles
- GIVEN all four projects are registered in the solution
- WHEN `dotnet build HackerRank1.sln` runs
- THEN the build succeeds without circular references
- AND dependencies point inward

### Requirement: Application Use Cases and Abstractions

Application MUST define Library and Book services and repository contracts. Services MUST use those contracts and MUST NOT query `LibraryContext`.

#### Scenario: Existing use case succeeds
- GIVEN a repository returns the required Library or Book data
- WHEN an Application service executes the corresponding operation
- THEN it returns the expected result through its contract
- AND no EF type is required by the service

#### Scenario: Resource does not exist
- GIVEN a repository cannot find the requested resource
- WHEN the use case executes
- THEN Application returns a not-found outcome for the existing HTTP response

### Requirement: Infrastructure Persistence

Infrastructure MUST implement Application repositories with `LibraryContext`. I/O MUST use asynchronous EF APIs where available and SHOULD propagate cancellation.

#### Scenario: Repository persistence
- GIVEN a valid Application repository request
- WHEN Infrastructure executes it
- THEN the equivalent EF operation runs asynchronously
- AND the persisted result matches current behavior

### Requirement: Thin API Composition

Controllers MUST only validate basic input, invoke Application services, and translate outcomes. They MUST NOT contain business rules or EF queries.

#### Scenario: Controller request flow
- GIVEN a valid existing endpoint request
- WHEN its controller handles the request
- THEN it invokes the corresponding Application service
- AND returns the established status code without accessing `LibraryContext`

### Requirement: DTO Boundary and Manual Mapping

Api/Application boundaries MUST use DTOs instead of persistence entities. Mapping MUST be explicit without a mapping library.

#### Scenario: Response mapping
- GIVEN an Application result containing domain data
- WHEN Api creates the response
- THEN the established JSON shape is preserved through manual mapping
- AND no persistence-specific type is serialized

### Requirement: External API Parity

Current routes, verbs, validation, status codes, JSON shapes, JWT, CORS, and Swagger behavior MUST remain unchanged.

#### Scenario: Integration parity
- GIVEN the existing integration-test scenarios
- WHEN `dotnet test HackerRank1.sln` runs against the refactored host
- THEN all scenarios pass without changed expectations

#### Scenario: Authenticated Swagger host
- GIVEN the Api runs in Development
- WHEN Swagger and protected endpoints are exercised
- THEN Swagger remains available
- AND JWT success and failure behavior matches the original API

### Requirement: Credential Safety

Tracked artifacts, logs, tests, and documentation MUST NOT contain Supabase or JWT secrets. Runtime configuration MUST support external or ignored configuration.

#### Scenario: Repository credential scan
- GIVEN the complete refactor candidate
- WHEN tracked files are scanned for supplied secrets
- THEN no credential value is present

### Requirement: Migration and Schema Preservation

Infrastructure MUST preserve migration `20260528004745_InitialCreate`, its snapshot/history identity, and the existing `Libraries` and `Books` tables, keys, columns, foreign key, cascade behavior, and index. The refactor MUST NOT require recreation, rename, or deletion of existing Supabase objects.

#### Scenario: Migration history remains compatible
- GIVEN a database containing the applied InitialCreate migration
- WHEN EF lists migrations through the refactored startup and context
- THEN `20260528004745_InitialCreate` remains recognized as applied
- AND no replacement initial migration is introduced

#### Scenario: Schema drift check
- GIVEN the existing model snapshot and refactored mappings
- WHEN pending schema changes are inspected
- THEN no destructive or schema-altering operation is required