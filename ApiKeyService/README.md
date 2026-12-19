# API Key Microservice

A production-ready API Key management microservice built with .NET 8, following Clean Architecture and DDD + CQRS patterns.

## 📋 Table of Contents

- [Overview](#overview)
- [Quick Start](#quick-start)
- [Architecture](#architecture)
- [Project Structure](#project-structure)
- [Key Features](#key-features)
- [Getting Started](#getting-started)
- [Development Guidelines](#development-guidelines)
- [Documentation](#documentation)

---

## 🎯 Overview

This microservice provides secure API key management with:
- **Secure Key Generation** - Cryptographically secure API keys
- **Argon2id Hashing** - Industry-standard password hashing
- **Scope-Based Authorization** - Fine-grained access control
- **Dynamic Scope Mapping** - Configure endpoint permissions at runtime
- **Key Lifecycle Management** - Create, rotate, revoke, delete
- **Usage Tracking** - Monitor API key usage patterns
- **Caching** - High-performance validation with cache invalidation

---

## 🚀 Quick Start

### Prerequisites

- .NET 8.0 SDK
- SQL Server (LocalDB works for development)
- Visual Studio 2022 or VS Code

### Run Locally

```bash
# 1. Restore dependencies
dotnet restore

# 2. Update connection string in appsettings.Development.json
# ConnectionStrings:DefaultConnection = "your-connection-string"

# 3. Run the application
cd API/ApiKeyService.API
dotnet run

# Application runs on: https://localhost:5001
# Swagger UI: https://localhost:5001/swagger
```

### First API Call

```bash
# Create an API key (requires JWT authentication)
POST /api/v1/apikeys
Authorization: Bearer <your-jwt-token>
Content-Type: application/json

{
  "label": "My First API Key",
  "scopes": ["read:properties", "list:apikeys"],
  "expiresAt": null
}
```

---

## 🏗️ Architecture

This microservice follows **Clean Architecture** with **DDD + CQRS** patterns:

```
┌─────────────────────────────────────────┐
│           API Layer                     │
│  (Controllers, Authentication, Authz)   │
└──────────────┬──────────────────────────┘
               │
┌──────────────▼──────────────────────────┐
│        Application Layer                │
│  (Commands, Queries, Handlers, Services)│
└──────────────┬──────────────────────────┘
               │
┌──────────────▼──────────────────────────┐
│         Domain Layer                    │
│  (Entities, Value Objects, Events)      │
└─────────────────────────────────────────┘
               ▲
┌──────────────┴──────────────────────────┐
│      Infrastructure Layer               │
│  (Database, Caching, External Services) │
└─────────────────────────────────────────┘
```

### Dependency Rules

- ✅ **API** depends on **Application**, **Domain**, **Infrastructure**
- ✅ **Application** depends on **Domain**
- ✅ **Infrastructure** depends on **Domain**, **Application**
- ✅ **Domain** has **NO dependencies** (pure business logic)

---

## 📁 Project Structure

```
ApiKeyService/
├── API/                              # API Layer (HTTP endpoints)
│   └── ApiKeyService.API/
│       ├── Controllers/              # HTTP controllers
│       ├── Authentication/           # API key authentication
│       ├── Authorization/            # Scope-based authorization
│       ├── Behaviors/                # MediatR pipeline behaviors
│       ├── Middleware/               # Exception handling
│       └── Program.cs                # Application entry point
│
├── Application/                      # Application Layer (Use Cases)
│   └── ApiKeyService.Application/
│       ├── Commands/                 # Write operations (CQRS)
│       ├── Queries/                  # Read operations (CQRS)
│       ├── Events/                   # Event handlers
│       ├── Models/                   # Request/Response DTOs
│       ├── Services/                 # Application services
│       └── Mappings/                 # Domain to DTO mappings
│
├── Domain/                           # Domain Layer (Core)
│   └── ApiKeyService.Domain/
│       ├── DomainObjects/            # Aggregates (ApiKey, ScopeDefinition, etc.)
│       ├── ValueObjects/             # Value objects (ApiKeyId, UserId, etc.)
│       ├── Events/                   # Domain events
│       ├── Interfaces/               # Repository and service interfaces
│       └── Exceptions/               # Domain exceptions
│
├── Infrastructure/                   # Infrastructure Layer
│   ├── ApiKeyService.DataAccess/     # EF Core DbContext, Repositories
│   └── ApiKeyService.Infrastructure/ # External services (hashing, caching)
│
└── Client/                           # Client Library
    └── ApiKeyService.Client/         # NuGet package for consuming services
```

---

## ✨ Key Features

### 1. Secure API Key Management
- Cryptographically secure key generation
- Argon2id password hashing (OWASP recommended)
- Keys shown only once during creation
- Secure key rotation

### 2. Scope-Based Authorization
- Fine-grained permissions (`read:properties`, `write:users`, etc.)
- Dynamic scope mapping (configure endpoint permissions at runtime)
- Admin wildcard scopes (`admin:*`, `admin:properties`)
- Resource-level admin scopes

### 3. CQRS Pattern
- **Commands** for write operations (Create, Update, Delete)
- **Queries** for read operations (Get, List, Search)
- Clear separation of read and write models

### 4. Domain Events
- Event-driven architecture
- Automatic event dispatching after database commits
- Application and Infrastructure handlers

### 5. Performance
- In-memory caching for validation results
- Batch usage tracking
- Request coalescing for hash computation

---

## 🎓 Getting Started for New Developers

### 1. Understanding the Architecture

Read these documents in order:
1. [Architecture Overview](./docs/ARCHITECTURE.md) - System design and patterns
2. [Adding a New Endpoint](./docs/ADDING_ENDPOINT.md) - Step-by-step guide
3. [Domain Events](./HOW_DOMAIN_EVENTS_WORK.md) - How events flow
4. [Domain Operations](./WHY_DOMAIN_OPERATIONS.md) - Why domain methods exist

### 2. Development Workflow

**To add a new feature:**
1. Start with **Domain** layer (entities, value objects, events)
2. Create **Application** layer (commands/queries, handlers)
3. Implement **Infrastructure** (repositories if needed)
4. Add **API** layer (controller endpoints)

**Example**: See [Adding a New Endpoint Guide](./docs/ADDING_ENDPOINT.md)

### 3. Key Concepts

- **Commands** = Write operations (POST, PUT, DELETE)
- **Queries** = Read operations (GET)
- **Domain Operations** = Business logic in entities (e.g., `ApiKey.Create()`)
- **Domain Events** = Events raised by domain operations
- **Result Pattern** = Consistent error handling

### 4. Code Examples

```csharp
// Creating an API key (Command)
var command = new CreateApiKeyCommand(userId, createdBy, request);
var result = await _mediator.Send(command, ct);
return ToCreatedResult(result, nameof(GetById), new { id = result.Value?.Id });

// Getting an API key (Query)
var query = new GetApiKeyByIdQuery(id, userId);
return ToResult(await _mediator.Send(query, ct));
```

---

## 📚 Documentation

### Getting Started
- **[Quick Start Guide](./docs/QUICK_START.md)** ⭐ - Start here for new developers
- **[Architecture Overview](./docs/ARCHITECTURE.md)** - System design and patterns

### Developer Guides
- **[Adding a New Endpoint](./docs/ADDING_ENDPOINT.md)** - Step-by-step guide
- **[Domain Events](./HOW_DOMAIN_EVENTS_WORK.md)** - How domain events flow
- **[Domain Operations](./WHY_DOMAIN_OPERATIONS.md)** - Why domain methods exist

### Layer Documentation
- **[Domain Layer](./docs/DOMAIN_LAYER.md)** - Domain entities and business logic
- **[Application Layer](./docs/APPLICATION_LAYER.md)** - Commands, queries, handlers
- **[Infrastructure Layer](./docs/INFRASTRUCTURE_LAYER.md)** - Database, caching, services
- **[API Layer](./docs/API_LAYER.md)** - Controllers, authentication, authorization

### API Documentation
- Swagger UI: `https://localhost:5001/swagger` (when running)

---

## 🛠️ Development Guidelines

### Code Style
- Use `sealed` classes where inheritance isn't needed
- Prefer `record` types for DTOs and value objects
- Use XML documentation comments for public APIs
- Follow C# naming conventions

### Testing
- Unit tests for domain logic (no dependencies)
- Integration tests for handlers (with in-memory database)
- API tests for endpoints

### Error Handling
- Use `Result<T>` pattern for consistent error handling
- Domain exceptions for business rule violations
- Application exceptions for application-level errors

---

## 🔐 Security

- API keys hashed with Argon2id (OWASP recommended)
- Scope-based authorization
- JWT authentication for management operations
- Audit logging for all operations

---

## 📦 Dependencies

### Frameworks
- .NET 8.0
- ASP.NET Core 8.0
- Entity Framework Core 8.0
- MediatR (CQRS)
- FluentValidation

### Key Packages
- `Konscious.Security.Cryptography.Argon2` - Password hashing
- `Microsoft.Extensions.Caching.Memory` - In-memory caching
- `Swashbuckle.AspNetCore` - Swagger/OpenAPI

---

## 🚢 Deployment

### Environment Variables
- `ConnectionStrings:DefaultConnection` - Database connection string
- `ApiKey:KeyPrefix` - API key prefix (e.g., "dk_live_")
- `ApiKey:Salt` - Salt for hashing
- `ApiKey:KeyLength` - API key length

### Health Checks
- `/health` - Database connectivity check

---

## 📞 Support

For questions or issues:
1. Check the [Documentation](./docs/) folder
2. Review existing code examples
3. Check [Architecture Overview](./docs/ARCHITECTURE.md)

