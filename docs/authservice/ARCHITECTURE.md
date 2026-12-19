# ApiKeyService Microservice - Architecture Documentation

## Table of Contents
1. [Overview](#overview)
2. [Architecture Diagram](#architecture-diagram)
3. [Layered Architecture](#layered-architecture)
4. [Core Components](#core-components)
5. [Data Flow](#data-flow)
6. [Security Architecture](#security-architecture)
7. [Database Schema](#database-schema)
8. [API Design](#api-design)
9. [Deployment Architecture](#deployment-architecture)
10. [Configuration](#configuration)

---

## Overview

**Service Name:** ApiKeyService  
**Purpose:** API key management and scope-based authorization microservice  
**Technology Stack:** .NET 8.0, ASP.NET Core, Entity Framework Core, Argon2id Hashing  
**Deployment:** Azure App Service (`appsvc-micsvc-apikey-dev`)

### Key Responsibilities
- API key generation and management
- API key validation
- Scope-based authorization
- Endpoint-to-scope mapping
- Dynamic scope authorization
- Request validation

---

## Architecture Diagram

```
┌─────────────────────────────────────────────────────────────┐
│                    Client Applications                       │
│              (Microservices, External APIs)                  │
└────────────────────┬────────────────────────────────────────┘
                     │ HTTPS
                     │ X-API-Key Header
                     │
┌────────────────────▼────────────────────────────────────────┐
│                  ApiKeyService API                           │
│  ┌──────────────────────────────────────────────────────┐   │
│  │  Controllers                                          │   │
│  │  - ApiKeysController (CRUD, validate)                │   │
│  │  - ScopesController (scope management)               │   │
│  │  - EndpointMappingsController (route mapping)        │   │
│  └──────────────────────────────────────────────────────┘   │
│  ┌──────────────────────────────────────────────────────┐   │
│  │  Authentication                                       │   │
│  │  - API Key Authentication (primary)                   │   │
│  │  - JWT Bearer Authentication (optional, via AuthSvc)  │   │
│  └──────────────────────────────────────────────────────┘   │
│  ┌──────────────────────────────────────────────────────┐   │
│  │  Authorization                                        │   │
│  │  - DynamicScopeAuthorizationHandler                   │   │
│  │  - Scope-based access control                         │   │
│  └──────────────────────────────────────────────────────┘   │
└────────────────────┬────────────────────────────────────────┘
                     │
┌────────────────────▼────────────────────────────────────────┐
│              Application Layer (CQRS)                        │
│  ┌──────────────────┐         ┌──────────────────┐        │
│  │   Commands       │         │     Queries       │        │
│  │  - CreateApiKey  │         │  - ValidateApiKey │        │
│  │  - RevokeApiKey  │         │  - ValidateRequest│        │
│  │  - RotateApiKey  │         │  - GetApiKey      │        │
│  └──────────────────┘         └──────────────────┘        │
│  ┌──────────────────────────────────────────────────────┐   │
│  │  Services                                             │   │
│  │  - ApiKeyHashingService (Argon2id)                   │   │
│  │  - ApiKeyValidationCache (in-memory cache)           │   │
│  │  - ScopeResolutionService                            │   │
│  └──────────────────────────────────────────────────────┘   │
└────────────────────┬────────────────────────────────────────┘
                     │
┌────────────────────▼────────────────────────────────────────┐
│                  Domain Layer                                │
│  ┌──────────────────┐         ┌──────────────────┐        │
│  │    Entities      │         │  Value Objects    │        │
│  │  - ApiKey        │         │  - ApiKeyId      │        │
│  │  - ScopeDefinition│        │  - Scope         │        │
│  │  - ScopeAction   │         │  - Route         │        │
│  │  - ScopeResource │         │  - HttpMethodType│        │
│  │  - EndpointMapping│        │                  │        │
│  └──────────────────┘         └──────────────────┘        │
│  ┌──────────────────────────────────────────────────────┐   │
│  │  Domain Events                                         │   │
│  │  - ApiKeyCreatedEvent                                 │   │
│  │  - ApiKeyRevokedEvent                                 │   │
│  │  - ApiKeyRotatedEvent                                 │   │
│  └──────────────────────────────────────────────────────┘   │
└────────────────────┬────────────────────────────────────────┘
                     │
┌────────────────────▼────────────────────────────────────────┐
│              Infrastructure Layer                            │
│  ┌──────────────────┐         ┌──────────────────┐        │
│  │  Repositories    │         │    Services       │        │
│  │  - ApiKeyRepo    │         │  - ApiKeyHashing  │        │
│  │  - ScopeRepo     │         │  - ValidationCache│       │
│  │  - EndpointRepo  │         │                   │        │
│  └──────────────────┘         └──────────────────┘        │
│  ┌──────────────────────────────────────────────────────┐   │
│  │  Database Context (EF Core)                            │   │
│  │  - ApiKeyServiceDbContext                             │   │
│  └──────────────────────────────────────────────────────┘   │
└────────────────────┬────────────────────────────────────────┘
                     │
         ┌───────────┴───────────┐
         │                       │
┌────────▼────────┐    ┌─────────▼─────────┐
│   SQL Server    │    │   AuthService      │
│   (Database)    │    │  (JWT Validation)  │
└─────────────────┘    └───────────────────┘
```

---

## Layered Architecture

### 1. API Layer (`ApiKeyService.API`)
**Responsibilities:**
- HTTP request/response handling
- API key authentication
- Scope-based authorization
- Input validation
- Exception handling

**Key Components:**
- `ApiKeysController` - API key CRUD and validation
- `ScopesController` - Scope management
- `EndpointMappingsController` - Endpoint mapping management
- `DynamicScopeAuthorizationHandler` - Dynamic scope checking
- `MediatRApiKeyValidator` - API key validation handler

### 2. Application Layer (`ApiKeyService.Application`)
**Responsibilities:**
- Business logic orchestration
- CQRS pattern implementation
- Command/Query handlers
- Service interfaces
- DTOs and models

**Key Components:**
- **Commands:**
  - `CreateApiKeyCommand` / `CreateApiKeyCommandHandler`
  - `RevokeApiKeyCommand` / `RevokeApiKeyCommandHandler`
  - `RotateApiKeyCommand` / `RotateApiKeyCommandHandler`
  
- **Queries:**
  - `ValidateApiKeyQuery` / `ValidateApiKeyQueryHandler`
  - `ValidateRequestQuery` / `ValidateRequestQueryHandler`
  - `GetApiKeyQuery` / `GetApiKeyQueryHandler`
  
- **Services:**
  - `IApiKeyHashingService` / `ApiKeyHashingService`
  - `IApiKeyValidationCache` / `ApiKeyValidationCache`

### 3. Domain Layer (`ApiKeyService.Domain`)
**Responsibilities:**
- Domain entities and business rules
- Value objects
- Domain events
- Domain exceptions

**Key Components:**
- **Entities:**
  - `ApiKey` - API key aggregate root
  - `ScopeDefinition` - Scope definition entity
  - `ScopeAction` - Action entity (read, write, delete)
  - `ScopeResource` - Resource entity (apikeys, users, etc.)
  - `EndpointScopeMapping` - Route-to-scope mapping
  
- **Value Objects:**
  - `ApiKeyId`, `Scope`, `Route`, `HttpMethodType`
  
- **Events:**
  - `ApiKeyCreatedEvent`
  - `ApiKeyRevokedEvent`
  - `ApiKeyRotatedEvent`

### 4. Infrastructure Layer (`ApiKeyService.Infrastructure`)
**Responsibilities:**
- Data persistence (EF Core)
- Repository implementations
- External service integrations
- Database seeding

**Key Components:**
- `ApiKeyServiceDbContext` - EF Core database context
- `ApiKeyRepository`, `ScopeRepository`, `EndpointMappingRepository`
- `ApiKeyHashingService` - Argon2id hashing
- `ApiKeyValidationCache` - In-memory validation cache
- `DatabaseSeeder` - Initial data seeding

---

## Core Components

### 1. API Key Hashing Service
**Purpose:** Secure API key hashing using Argon2id

**Key Methods:**
- `HashApiKey()` - Hashes API key with Argon2id
- `VerifyApiKey()` - Verifies API key against hash

**Security Features:**
- Argon2id algorithm (memory-hard, resistant to GPU attacks)
- Salt from configuration (Key Vault)
- Key prefix: `dk_` (Datum Key)
- Key length: 43 characters

### 2. API Key Validation Cache
**Purpose:** Performance optimization for API key validation

**Implementation:**
- In-memory cache (MemoryCache)
- TTL: 5 minutes (configurable)
- Cache key: `apikey:validation:{hash}`

**Cache Strategy:**
- Cache hit: Return cached validation result
- Cache miss: Validate against database, cache result

### 3. Dynamic Scope Authorization Handler
**Purpose:** Scope-based authorization for API endpoints

**How It Works:**
1. Extract API key from request
2. Resolve endpoint mapping (HTTP method + route)
3. Get required scopes for endpoint
4. Check if API key has required scopes
5. Allow or deny access

**Fail-Closed Behavior:**
- If no endpoint mapping exists → **Deny access**
- If API key lacks required scopes → **Deny access**
- Only allow if explicit mapping exists and scopes match

### 4. Endpoint Scope Mapping
**Purpose:** Maps HTTP routes to required scopes

**Example Mappings:**
```
GET  /api/v1/apikeys        → ["apikeys:read"]
POST /api/v1/apikeys        → ["apikeys:write"]
DELETE /api/v1/apikeys/{id} → ["apikeys:delete"]
GET  /api/v1/users          → ["users:read"]
POST /api/v1/users          → ["users:write"]
```

**Configuration:**
- Stored in `EndpointScopeMappings` table
- Can be managed via API
- Supports wildcards (future enhancement)

---

## Data Flow

### API Key Validation Flow
```
1. Client → Request with X-API-Key header
2. ApiKeyAuthenticationHandler:
   a. Extract API key from header
   b. Check cache (ApiKeyValidationCache)
   c. If cache miss: Validate against database
   d. Hash API key and compare with stored hash
   e. Check if key is active and not expired
   f. Cache validation result
3. Set user identity with API key claims
```

### Request Validation Flow
```
1. Client → POST /api/v1/apikeys/validate-request
2. ApiKeysController → ValidateRequestQuery
3. ValidateRequestQueryHandler:
   a. Validate API key (same as above)
   b. Resolve endpoint mapping (HTTP method + route)
   c. Get required scopes for endpoint
   d. Check if API key has required scopes
   e. Return validation result
```

### Scope Authorization Flow
```
1. Request → Protected endpoint
2. DynamicScopeAuthorizationHandler:
   a. Extract API key from authenticated user
   b. Get endpoint mapping for route
   c. Compare API key scopes with required scopes
   d. Allow or deny access
```

---

## Security Architecture

### Authentication
- **API Key Authentication** (Primary)
  - Header: `X-API-Key: dk_...`
  - Argon2id hashing
  - In-memory validation cache
  
- **JWT Bearer Authentication** (Optional)
  - Validates via AuthService
  - Used for management endpoints

### Authorization
- **Scope-Based Access Control**
  - Fine-grained permissions
  - Resource:Action format (e.g., `apikeys:read`)
  - Dynamic scope checking
  
- **Fail-Closed Security**
  - Unmapped endpoints denied by default
  - Explicit scope mappings required
  - No default permissions

### API Key Security
- **Argon2id Hashing** - Memory-hard algorithm
- **Key Prefix** - `dk_` prefix validation
- **Key Length** - Fixed 43 characters
- **Expiration** - Optional expiration dates
- **Revocation** - Immediate invalidation

---

## Database Schema

### Tables

#### ApiKeys
- `Id` (PK, int, IDENTITY)
- `UserId` (int, FK)
- `KeyHash` (nvarchar) - Argon2id hash
- `Label` (nvarchar)
- `Scopes` (nvarchar) - JSON array of scopes
- `IsActive` (bit)
- `IsRevoked` (bit)
- `ExpiresAt` (datetime2, nullable)
- `LastUsedAt` (datetime2, nullable)
- `CreatedAt`, `UpdatedAt` (datetime2)

#### ScopeDefinitions
- `Id` (PK, int, IDENTITY)
- `Name` (nvarchar, unique) - e.g., "apikeys:read"
- `Description` (nvarchar)
- `ResourceId` (FK, int)
- `ActionId` (FK, int)
- `IsActive` (bit)
- `CreatedAt`, `UpdatedAt` (datetime2)

#### ScopeResources
- `Id` (PK, int, IDENTITY)
- `Name` (nvarchar, unique) - e.g., "apikeys"
- `Description` (nvarchar)
- `IsActive` (bit)

#### ScopeActions
- `Id` (PK, int, IDENTITY)
- `Name` (nvarchar, unique) - e.g., "read"
- `Description` (nvarchar)
- `IsActive` (bit)

#### EndpointScopeMappings
- `Id` (PK, int, IDENTITY)
- `HttpMethod` (nvarchar) - GET, POST, PUT, DELETE, etc.
- `Route` (nvarchar) - e.g., "/api/v1/apikeys"
- `RequiredScopes` (nvarchar) - JSON array
- `IsActive` (bit)
- `CreatedAt`, `UpdatedAt` (datetime2)

**Indexes:**
- `IX_EndpointScopeMappings_HttpMethod_Route` - For fast lookup

---

## API Design

### Base URL
- **Development:** `https://appsvc-micsvc-apikey-dev.azurewebsites.net`
- **Local:** `https://localhost:5002`

### API Versioning
- All endpoints use `/api/v1/` prefix

### Payload Constraints (validate-request)

The `POST /api/v1/apikeys/validate-request` endpoint enforces the following limits to prevent abuse and ensure stable behavior:

| Constraint | Limit | Description |
|------------|--------|-------------|
| **Request body size** | 64 KB (65,536 bytes) | Maximum size of the JSON request body. Oversized requests receive `413 Payload Too Large`. |
| **Route length** | 2,048 characters | Maximum length of the `route` property. Longer values are rejected with `400 Bad Request` and a validation error. |
| **HTTP method** | One of: GET, POST, PUT, PATCH, DELETE, HEAD, OPTIONS, TRACE | Invalid values are rejected with `400 Bad Request`. |

Rejected requests (validation failures and payload-too-large) are logged for monitoring without including full request bodies. See [Security Architecture](#security-architecture) and exception-handling middleware.

### Response Format
```json
{
  "status": "success|error",
  "data": { ... },
  "message": "Optional message",
  "errors": [ ... ]
}
```

### Authentication
- **API Key:** `X-API-Key: dk_...` (primary)
- **JWT Bearer:** `Authorization: Bearer {token}` (optional, for management)

---

## Deployment Architecture

### Azure App Service
**Service Name:** `appsvc-micsvc-apikey-dev`  
**Platform:** .NET 8.0  
**Runtime Stack:** .NET Core

### Configuration Sources
1. **appsettings.json** - Base configuration
2. **appsettings.{Environment}.json** - Environment-specific
3. **Azure Key Vault** - Secrets (API key salt, connection strings)
4. **Application Settings** - Azure App Service settings

### Dependencies
- **SQL Server** - API key and scope storage
- **Azure Key Vault** - API key hashing salt
- **AuthService** - JWT token validation (optional)

### Scaling
- **Horizontal Scaling** - Multiple instances supported
- **Session Affinity** - Not required (stateless)
- **Validation Cache** - Consider distributed cache (Redis) for multi-instance

---

## Configuration

### API Key Configuration
```json
{
  "ApiKey": {
    "KeyPrefix": "dk_",
    "KeyLength": 43,
    "HeaderName": "X-API-Key",
    "CacheExpirationMinutes": 5,
    "UsageTrackerBatchSize": 100,
    "UsageTrackerFlushIntervalSeconds": 30,
    "Salt": "salt-from-keyvault"
  }
}
```

### Connection Strings
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=...;Database=...;..."
  }
}
```

### Microservices Configuration
```json
{
  "Microservices": {
    "AuthService": {
      "BaseUrl": "https://appsvc-micsvc-auth-dev.azurewebsites.net",
      "TimeoutSeconds": 30
    }
  }
}
```

### Database Seeding
- **Scope Actions:** read, write, delete (seeded on startup)
- **Scope Resources:** apikeys, users, etc. (seeded on startup)
- **Scope Definitions:** Combinations of resources and actions (seeded on startup)

---

## Best Practices

### Security
1. ✅ Use HTTPS only
2. ✅ Store API key salt in Key Vault
3. ✅ Implement fail-closed authorization
4. ✅ Rotate API keys regularly
5. ✅ Monitor API key usage

### Performance
1. ✅ Use async/await throughout
2. ✅ Implement validation caching
3. ✅ Use connection pooling
4. ✅ Monitor database query performance
5. ✅ Consider distributed cache for multi-instance

### Maintainability
1. ✅ Follow CQRS pattern
2. ✅ Use dependency injection
3. ✅ Implement proper logging
4. ✅ Write unit tests
5. ✅ Document scope mappings

---

## Contact

For questions or issues:
- **Team:** ApiKeyService Development Team
- **Repository:** `Microservices/ApiKeyService`
- **Documentation:** See `README.md` in repository root

