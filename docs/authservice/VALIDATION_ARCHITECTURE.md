# Validation Architecture - Domain vs Application Layer

## Overview

This document clarifies the separation of concerns between application-layer validators (FluentValidation) and domain-layer invariants (domain entity validation).

## Principle

### Application Layer Validators (FluentValidation)
- **Purpose**: Validate command/query inputs (format, required fields, application policies)
- **Location**: `ApiKeyService.Application/Commands/*/Validators/`
- **When**: Execute before domain layer is invoked (via MediatR pipeline)
- **Focus**: Input validation, format validation, application-level policies

### Domain Layer Validation
- **Purpose**: Enforce domain invariants and business rules
- **Location**: Domain entities (e.g., `ApiKey.Create()`) and value objects (e.g., `Scope.From()`)
- **When**: Execute when domain operations are performed
- **Focus**: Business invariants that must always be true

## Current Implementation

### Application Layer (`CreateApiKeyCommandValidator`)

Validates:
- ✅ **Input format**: `UserId > 0`, `CreatedBy` not empty, `Label` not empty
- ✅ **Input constraints**: `Label` max 100 characters
- ✅ **Application policies**: 
  - Max 50 scopes allowed (application-level limit)
  - Max 100 years expiration (application-level policy)

### Application Layer (`ValidateRequestQueryValidator`)

Validates `/validate-request` payload:
- ✅ **Required fields**: `ApiKey`, `HttpMethod`, `Route` must be non-empty
- ✅ **Route length**: `Route` max 2,048 characters (payload constraint to prevent abuse)
- ✅ **HTTP method**: Must be one of GET, POST, PUT, PATCH, DELETE, HEAD, OPTIONS, TRACE

Request body size is enforced at the API layer via `[RequestSizeLimit(65536)]` (64 KB). Oversized requests return `413 Payload Too Large`.

### Domain Layer (`ApiKey.Create()`)

Validates:
- ✅ **Domain invariants**:
  - Label is required and max 100 characters
  - KeyHash is required
  - At least one scope is required
  - **Scopes must be unique (no duplicates)** ← Moved from application layer
  - CreatedBy is required
  - ExpiresAt must be in the future

### Value Objects (`Scope.From()`)

Validates:
- ✅ **Scope format**: Must be "action:resource"
- ✅ **Scope structure**: Action and resource parts must be valid
- ✅ **Scope constraints**: Max length, valid characters

## Why Duplicate Scopes Validation Moved to Domain Layer

### Before (Application Layer Only)
```csharp
// CreateApiKeyCommandValidator.cs
.Must(scopes => normalized.Count == normalized.Distinct().Count())
.WithMessage("Duplicate scopes are not allowed");
```

**Problem**: 
- This is a domain invariant, not an application policy
- If the domain layer was called directly (bypassing the validator), duplicates could slip through
- Domain layer should enforce all invariants to ensure data integrity

### After (Domain Layer)
```csharp
// ApiKey.Create()
var distinctScopes = scopes.Distinct().ToList();
if (distinctScopes.Count != scopes.Count)
    throw new ApiKeyDomainException("Duplicate scopes are not allowed");
_scopes = distinctScopes;
```

**Benefits**:
- Domain invariant is enforced at the domain layer (single source of truth)
- Cannot be bypassed by calling domain methods directly
- Ensures data integrity regardless of how ApiKey is created
- Defense in depth: Application layer can still validate for better UX, but domain ensures correctness

## Guidelines

### ✅ Application Layer Validators Should Validate:
- Input format (email format, required fields, etc.)
- Input ranges (max length, min/max values)
- Application-level policies (max 50 scopes, max 100 years expiration)
- Cross-cutting concerns (authentication, authorization context)

### ✅ Domain Layer Should Validate:
- Business invariants (no duplicate scopes, required fields)
- Domain rules (expiration must be in future, entity state transitions)
- Value object constraints (scope format, route format)

### ⚠️ Both Layers Can Validate (Defense in Depth):
- Some validations can exist in both layers:
  - **Application layer**: Provides early feedback (better UX, faster failure)
  - **Domain layer**: Ensures invariants cannot be bypassed (data integrity)
  - Example: "ExpiresAt must be in future" - validated in both layers

## Examples

### Good: Application Policy in Application Layer
```csharp
// Application layer - application policy
.Must(scopes => scopes != null && scopes.Count <= 50)
.WithMessage("Maximum 50 scopes allowed")
```
✅ This is an application-level limit (could be 100 in another app), not a domain invariant.

### Good: Domain Invariant in Domain Layer
```csharp
// Domain layer - domain invariant
var distinctScopes = scopes.Distinct().ToList();
if (distinctScopes.Count != scopes.Count)
    throw new ApiKeyDomainException("Duplicate scopes are not allowed");
```
✅ This is a domain invariant - an API key should never have duplicate scopes, regardless of application.

### Good: Defense in Depth (Both Layers)
```csharp
// Application layer - early feedback
.Must(expiresAt => expiresAt.HasValue && expiresAt.Value > DateTime.UtcNow)

// Domain layer - invariant enforcement
if (expiresAt.HasValue && expiresAt.Value < DateTime.UtcNow)
    throw new ApiKeyDomainException("ExpiresAt must be in the future");
```
✅ Both validate, but for different reasons:
- Application: Better UX (fail fast, clear error message)
- Domain: Data integrity (cannot be bypassed)

