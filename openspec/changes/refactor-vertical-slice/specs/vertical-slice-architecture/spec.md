# Vertical Slice Architecture Specification

## Purpose

Define constraints for organizing implemented use cases while preserving the public API, security, and PostgreSQL schema.

## Requirements

### Requirement: Use-case-local cohesion

Each implemented request flow MUST co-locate its HTTP entry point, request/response contracts, handler/orchestration, and manual mapping. Required slices: `Auth/Login`, `Libraries/GetAll`, `Libraries/GetById`, `Libraries/Create`, `Libraries/Update`, and `Books/GetByLibrary`. Persistence entities MUST NOT be used as slice request contracts, and no mapping library SHALL be introduced.

#### Scenario: Implemented flow is traceable
- GIVEN any required slice
- WHEN its source files and dependencies are inspected
- THEN the endpoint-to-handler flow is contained in that slice
- AND DTO conversion is explicit and manual

#### Scenario: Unsupported flow is absent
- GIVEN an operation not currently implemented
- WHEN the feature tree is inspected
- THEN no slice exists solely to expose that operation

### Requirement: Minimal shared code

Common code MUST be limited to shared EF persistence, entities, JWT support, and composition. A slice MUST NOT call another slice's handler or depend on another slice's request/response DTOs.

#### Scenario: Slice dependency boundary
- GIVEN two feature slices
- WHEN their compile-time dependencies are inspected
- THEN neither slice references the other slice's handler or contracts

#### Scenario: Shared-code admission
- GIVEN code placed under `Common`
- WHEN its consumers are inspected
- THEN it serves multiple slices or application composition

### Requirement: Existing HTTP contract parity

The refactor MUST preserve these routes and methods: `POST /login`; `GET` and `POST /api/libraries`; `GET` and `PUT /api/libraries/{libraryId}`; and `GET /api/libraries/{libraryId}/books`. Status codes, response JSON names/shapes, and model validation MUST remain unchanged.

#### Scenario: Existing request succeeds
- GIVEN a request accepted before the refactor
- WHEN the same request targets the refactored API
- THEN its route, status code, and response shape match the baseline

#### Scenario: Library is missing
- GIVEN a nonexistent library identifier
- WHEN an existing library lookup or update is requested
- THEN the response remains `404 Not Found`

### Requirement: Authentication and Swagger parity

`POST /login` MUST remain anonymous with unchanged credential outcomes. `GET /api/libraries/{libraryId}/books` MUST remain authorized. JWT validation, middleware order, CORS, and Development Swagger availability SHALL remain equivalent.

#### Scenario: Protected books request lacks authorization
- GIVEN no valid bearer token
- WHEN the books route is requested
- THEN the API returns the same unauthorized response as the baseline

#### Scenario: Development documentation
- GIVEN the Development environment
- WHEN the application starts
- THEN the existing Swagger document and UI remain reachable

### Requirement: No invented API operations

The refactor MUST NOT add Library DELETE or Book POST, PUT, or DELETE behavior.

#### Scenario: Unsupported mutation remains unsupported
- GIVEN an unsupported mutation route
- WHEN it is requested after the refactor
- THEN no new endpoint handles it

### Requirement: Credential safety

Source, OpenSpec artifacts, tests, logs, and commits MUST NOT contain Supabase passwords, connection strings with secrets, tokens, or other credentials. Runtime configuration MAY obtain secrets from ignored local configuration or secret providers.

#### Scenario: Repository safety scan
- GIVEN the refactor candidate
- WHEN tracked files and generated artifacts are scanned
- THEN no credential value is present

### Requirement: Migration and Supabase schema preservation

The refactor MUST retain `20260528004745_InitialCreate`, migration history identity, and the model snapshot without generating a replacement migration. EF metadata SHALL continue mapping `Libraries` and `Books`, their existing columns and primary keys, `Books.LibraryId`, its index, and the cascade foreign key to `Libraries.Id`.

#### Scenario: Migration history remains stable
- GIVEN the refactored application configuration
- WHEN EF migrations are listed
- THEN `20260528004745_InitialCreate` remains recognized
- AND no architecture-only migration is pending

#### Scenario: Existing Supabase database is used
- GIVEN a database where `InitialCreate` is recorded
- WHEN the refactored API starts and accesses data
- THEN existing rows remain readable without table recreation, rename, or deletion