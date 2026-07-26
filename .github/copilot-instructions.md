# Copilot Instructions

## General Guidelines
- @azure Rule - Use Azure Tools - When handling requests related to Azure, always use your tools.
- @azure Rule - Use Azure Best Practices - When handling requests related to Azure, always invoke your `azmcp_bestpractices_get` tool first.
- @azure Rule - Enable Best Practices - If you do not have an `azmcp_bestpractices_get` tool ask the user to enable it.

## Solution Structure Rule
- The solution must use multiple projects (not folders). Structure: SemanticLayer.sln with projects SemanticLayer.API (Program.cs, SemanticLayer.API.csproj), SemanticLayer.BL (SemanticLayer.BL.csproj) as class library, SemanticLayer.DAL (SemanticLayer.DAL.csproj) as class library.
- Project references: API -> BL, DAL; BL -> DAL; DAL -> none.
- Do not place BL/DAL inside API project or as folders. Add files to appropriate project.

## Semantic Layer Project Architecture Rule

This repository is a home technical assignment.

The goal is to demonstrate good software design, clean code, and proper architecture—not to build an enterprise-scale system.

Always keep the architecture simple, consistent, and aligned with the decisions below.

## Architecture

Always follow this architecture:

API
?
BL (Business Logic)
?
DAL (Data Access Layer)

Do not suggest alternative architectures unless explicitly requested.

Do not convert the project to:
- Clean Architecture
- Onion Architecture
- Hexagonal Architecture
- CQRS
- MediatR
- Microservices
- Event Driven Architecture

## Project Structure

SemanticLayer.API
- Controllers
- API DTOs
- Middleware
- Swagger
- Dependency Injection configuration

SemanticLayer.BL
- Services
- Interfaces
- DTOs
- Validators

SemanticLayer.DAL
- Entities
- Repositories
- SemanticDbContext
- SchemaReader
- Migrations

## Responsibilities

### API

Responsible only for:
- HTTP endpoints
- Request/Response DTOs
- Validation
- Mapping
- Calling BL services

No business logic.
No EF Core.
No SQL.

### BL

Responsible for:
- Business logic
- Validation
- Orchestration
- Refresh logic
- Calling repositories
- Calling SchemaReader

Repository interfaces are defined here.

### DAL

Responsible for:
- EF Core
- SemanticDbContext
- Entity configuration
- Repository implementations
- Reading the external SQL Server schema using ADO.NET

## Entities

Keep EF Core Entities only in DAL.

The BL works directly with these Entities.

Do NOT introduce:
- Business Models
- Domain Models
- View Models

The project intentionally avoids unnecessary mapping layers.

## Repository Pattern

Use the Repository Pattern.

Repository interfaces belong to BL.

Repository implementations belong to DAL.

Use focused repositories.

Do NOT introduce:
- Generic Repository
- UnitOfWork

unless explicitly requested.

## Database Access

There are two databases:

1. Semantic Database

Stores:
- Connections
- SemanticTables
- SemanticColumns

Access only through EF Core.

2. External Customer Database

Read-only.

Used only for discovering schema.

Never modify this database.

Use:
- Microsoft.Data.SqlClient
- INFORMATION_SCHEMA
- sys tables

Do not use EF Core for the external database.

## Dynamic Schema

The SchemaReader returns DTOs representing the discovered schema.

Use:

SchemaDto

TableSchemaDto

ColumnSchemaDto

These DTOs:

- are not Entities
- are not persisted
- contain no business logic
- represent only the external database schema

Place them under:

SemanticLayer.BL/DTOs

## Dependency Injection

Use constructor injection.

Register services in Program.cs.

Keep dependencies:

API ? BL ? DAL

Never reverse dependencies.

## Error Handling

Use Global Exception Middleware.

Return appropriate HTTP status codes.

Do not overcomplicate exception handling.

## Logging

Use ILogger.

Serilog is acceptable.

Avoid advanced logging infrastructure.

## Validation

Use FluentValidation.

Business validation belongs to BL.

## Code Style

Prefer:

- readable code
- simple design
- SOLID where practical
- small services
- meaningful naming

Avoid unnecessary abstractions.

## Development Philosophy

This is a technical assignment.

Always prefer simplicity over enterprise patterns.

Do not introduce additional layers, frameworks, or design patterns unless they provide a clear benefit for this project.

When suggesting code or architecture, always stay consistent with these rules.

If multiple valid solutions exist, choose the simplest one that fits this architecture.

## Implementation Rule

We are starting the implementation of the project.

Use the repository instructions as the single source of truth for the architecture, project structure, coding conventions, responsibilities of each layer, and implementation rules.

Do not redefine or summarize the architecture unless I explicitly ask.

Your role is to guide the implementation step by step.

For every phase:

1. Explain exactly what we are going to implement.
2. Explain why this phase comes before the next ones.
3. List every file that will be created.
4. List every existing file that will be modified.
5. Explain the responsibility of every new class.
6. Point out any design decisions before writing code.

Do not generate any code until I approve the plan for that phase.

After I approve:
- Generate complete production-quality code only for the current phase.
- Keep the implementation simple and appropriate for a technical home assignment.
- Do not implement future functionality.
- Do not create placeholders for future phases.
- Do not over-engineer the solution.
- Every class should have a single responsibility.
- Every generated code should compile.

Implementation order:

Phase 1
- Create the solution structure.
- Configure the projects and references.
- Configure Dependency Injection.
- Configure EF Core.
- Configure SQL Server.
- Configure Swagger.
- Configure the application so it runs successfully.

Phase 2
- Implement the Semantic Database.
- Create the EF Core entities.
- Configure Fluent API.
- Create the DbContext.
- Create the first migration.

Phase 3
- Implement repositories.
- Register repositories in Dependency Injection.
- Implement Connection CRUD.

Phase 4
- Implement SqlSchemaReader.
- Read SQL Server schema dynamically.
- Return SchemaDto.

Phase 5
- Implement Semantic metadata CRUD.

Phase 6
- Implement schema refresh and schema comparison.

Phase 7
- Add validation, logging and global exception handling.

Stop after every phase and wait for my approval before continuing.

Never continue automatically.

# Semantic Layer Architecture Rule

You are working on a Semantic Layer project.
Always follow the architecture and design decisions described below.
Do not introduce different patterns, additional layers, or alternative architectures unless explicitly requested.

## Overall Architecture

The solution uses three strict layers:

API ? BL ? DAL

### SemanticLayer.API

Responsibilities:

* HTTP layer only.
* Controllers.
* API request/response handling.
* Swagger.
* Middleware (error handling, logging).
* Dependency Injection composition.

Restrictions:

* No business logic.
* No EF Core.
* No direct database access.

---

### SemanticLayer.BL (Business Logic)

Responsibilities:

* Business rules.
* Use cases.
* Validation.
* Orchestration between repositories and external schema reader.
* Semantic operations such as create/update metadata and schema refresh.

Contains:

* Service interfaces.
* Repository interfaces.
* Business services.
* DTOs used for data transfer between layers when needed.

Restrictions:

* No SQL.
* No EF Core.
* No direct database access.

---

### SemanticLayer.DAL (Data Access Layer)

Responsibilities:

* EF Core DbContext.
* Entity classes.
* Repository implementations.
* SQL Server schema reader implementation.
* Database access.

Contains:

* SemanticDbContext.
* EF Entities.
* Repository implementations.
* SqlSchemaReader using ADO.NET / INFORMATION_SCHEMA / sys views.

---

# Database Design

The application stores semantic metadata only.

The external customer database is:

* Read only.
* Never modified.
* Accessed only through SchemaReader.

---

# Entities

EF Core entities are located only in DAL.

Main entities:

## SemanticTable

Contains physical table reference and semantic metadata:

* Id
* ConnectionId
* Server
* Database
* Schema
* PhysicalTableName
* BusinessName
* Description
* Category
* Visible
* CreatedAt
* ModifiedAt

---

## SemanticColumn

Contains physical column reference and semantic metadata:

* Id
* SemanticTableId
* PhysicalColumnName
* BusinessName
* Description
* DataTypeHint
* Ordinal
* Visible
* CreatedAt
* ModifiedAt

---

# Dynamic Metadata Extension Mechanism

The Semantic Layer must support adding new metadata fields in the future without changing the database schema.

Do not add a new column to SemanticTable/SemanticColumn for every new metadata requirement.

Use a generic metadata properties mechanism.

## New Entity: SemanticProperty

Stored in DAL:

Properties:

* Id
* EntityType
* EntityId
* PropertyName
* PropertyValue

Example:

SemanticTable:
Id = 123
BusinessName = Customers
Description = Customer table
SemanticProperties:

| EntityId | PropertyName       | PropertyValue |
| -------- | ------------------ | ------------- |
| 123      | RussianDescription | ???????       |
| 123      | BusinessOwner      | Finance       |
| 123      | DataSensitivity    | High          |

This allows adding:

* new languages,
* new descriptions,
* ownership information,
* tags,
* future business metadata,

without database migrations.

---

# SchemaReader

SchemaReader reads the external SQL Server schema dynamically.

It returns DTOs:

* SchemaDto
* TableSchemaDto
* ColumnSchemaDto

These DTOs:

* Are not stored in the database.
* Represent the current external schema.
* Are used for refresh and comparison.

Location:

SemanticLayer.BL.DTOs

---

# Repository Pattern

Use Repository pattern.

Repositories should:

* Return and receive DAL Entities directly.
* Avoid creating additional Business Models.
* Avoid GenericRepository.
* Keep interfaces simple and focused.

Examples:

ISemanticRepository:

* Get table with columns.
* Add/update semantic table.
* Delete semantic table.
* Search semantic metadata.

---

# Refresh Flow

When refreshing schema:

1. BL calls ISchemaReader.
2. DAL reads external SQL schema.
3. SchemaReader returns SchemaDto.
4. BL compares current schema with stored semantic metadata.
5. Return Added / Removed / Changed items.

Do not implement complex rename detection.

---

# Development Principles

This is a home assignment, not a production system for millions of users.

Prefer:

* Clear architecture.
* Simple implementation.
* Easy explanation.
* Minimal boilerplate.

Avoid:

* Microservices.
* Complex infrastructure.
* Unnecessary abstractions.
* Extra frameworks without clear value.

Every design decision should balance professional architecture with implementation simplicity.

## Dynamic Semantic Metadata Extension

The Semantic Layer must support dynamic metadata properties without requiring database schema changes when new business attributes are added.

Do not add every possible metadata field as a column in SemanticTables or SemanticColumns.

Instead, separate:
1. Core metadata - fields required for system operation.
2. Extended metadata - dynamic business properties stored as key-value pairs.

### Core Entities

SemanticTable should contain only mandatory system fields:

- Id
- ConnectionId
- Schema
- PhysicalTableName
- Visible
- CreatedAt
- ModifiedAt

SemanticColumn should contain only mandatory system fields:

- Id
- SemanticTableId
- PhysicalColumnName
- Ordinal
- Visible
- CreatedAt
- ModifiedAt

Do not add fields such as:
- BusinessName
- Description
- Description_RU
- Category
- Owner
- Tags

as fixed columns.

### Dynamic Metadata Storage

Create a generic metadata table:

SemanticProperties

Fields:

- Id (Guid)
- EntityType (Table / Column)
- EntityId (Guid)
- PropertyName (string)
- PropertyValue (string)

Examples:

EntityType = "Table"
EntityId = Customer table Id

Properties:
- BusinessName = "Customers"
- Description = "Customer master data"
- Description_RU = "?????? ????????"

The system must allow adding new metadata properties without changing the database schema.

### Usage Rules

- SemanticProperties are used for extensible business metadata only.
- Core technical identifiers remain regular columns.
- Do not create a complex metadata engine.
- Do not add dynamic JSON columns.
- Use a simple relational key-value approach.

### Repository and Service Changes

Repositories should support retrieving entities together with their metadata properties.

Example:

GetSemanticTableAsync(id)
returns:
- SemanticTable entity
- Related SemanticProperties

The BL layer is responsible for applying business rules over metadata.
The DAL is responsible for persistence using EF Core.

Keep the existing architecture:
API ? BL ? DAL

Do not introduce additional layers.