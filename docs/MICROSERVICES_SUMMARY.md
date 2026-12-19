# Microservices Summary

## Overview

This document provides a comprehensive summary of each microservice in the Datum platform, including features, completed work, current work, and planned work.

---

## 🔐 AuthService

### Features & Responsibilities

**Core Features:**
- **Authentication & Authorization**
  - User login/logout
  - JWT token generation and validation
  - Token refresh mechanism
  - Password management (reset, change, OTP verification)
  - User registration
- **Multi-Tenancy**
  - Configuration/tenant management
  - Tenant resolution via `X-Activation-Key` + `X-Site-URL` headers
  - Configuration activation and validation
- **User Management**
  - User CRUD operations
  - User address and contact mapping
  - Agent management (child site agents)
  - Admin user identification
- **Security**
  - Token blacklisting
  - Password hashing (BCrypt)
  - OTP verification
  - Email verification

**Database Tables Owned:**
- `Users`, `UserAddressDetails`, `UserContactMapping` (primary owner)
- `Configurations` (primary owner)
- `UserRefreshTokens`, `UserOtpCheck`, `EmailOtpVerification`
- `UserVerification`, `PasswordResets`
- Identity tables: `AspNetUsers`, `AspNetRoles`, `AspNetUserRoles`, etc.

**API Endpoints:**
- `POST /api/v1/auth/login` - User login
- `POST /api/v1/auth/register` - User registration
- `POST /api/v1/auth/validate` - Token validation (used by other services)
- `POST /api/v1/auth/refresh` - Refresh token
- `POST /api/v1/configuration/resolve` - Tenant resolution
- `GET /api/v1/configuration/{id}` - Get configuration
- `GET /api/v1/agents` - Get agents
- Various password and OTP endpoints

### ✅ What's Been Done

1. **Core Authentication**
   - JWT token generation and validation
   - User login/logout functionality
   - Password reset and change
   - OTP verification system
   - Token refresh mechanism

2. **Multi-Tenancy Support**
   - Configuration management
   - Tenant resolution service
   - Shared tenant resolution middleware (moved to `Datum.Shared.Api`)
   - Support for `X-Activation-Key` and `X-Site-URL` headers

3. **User Management**
   - User CRUD operations
   - Agent management endpoints
   - Admin user identification
   - User address and contact mapping

4. **Infrastructure**
   - Azure Key Vault integration (using `datum-keyvault-staging`)
   - Database connectivity verification
   - Health checks
   - Swagger documentation
   - CORS configuration
   - Correlation ID tracking

5. **Configuration**
   - Staging and production `appsettings.json` files
   - Inter-service communication URLs configured
   - VS Code launch settings with fixed ports

### 🔄 Currently Working On

1. **Event-Driven Architecture** (In Progress)
   - Message bus infrastructure created (`Datum.Shared.Infrastructure/MessageBus`)
   - `IIntegrationEvent` interface defined
   - `IMessageBus` interface defined
   - `AzureServiceBusMessageBus` implementation created
   - `IntegrationEventPublisher` (MediatR handler) created
   - **Status**: Infrastructure ready, but not yet integrated into services

2. **Database Schema Alignment**
   - Fixed EF Core entity configurations
   - Aligned table names and column names with `datum_api` database
   - Fixed data type mismatches (Int16 vs Int32)

### 📋 Will Work On

1. **Event-Driven Architecture Integration**
   - Create integration events for `Configuration` (Created, Updated, Deleted)
   - Create integration events for `User` (Created, Updated, StatusChanged)
   - Publish events from AuthService when configurations/users are modified
   - Register message bus services in AuthService DI container
   - Configure Azure Service Bus connection

2. **Read Models for Other Services**
   - Other services will create read models/caches for Configuration and User data
   - Event handlers in consuming services to update read models

3. **Database Independence**
   - Migrate to database-per-service pattern
   - Remove direct database dependencies between services
   - Use events for cross-service data synchronization

---

## 🏢 PropertyService

### Features & Responsibilities

**Core Features:**
- **Property Management**
  - Property CRUD operations
  - Property search and filtering
  - Advanced property search
  - Property details retrieval
  - Property listing settings
- **Property Interactions**
  - Property favorites (add/remove/get favorites)
  - Property sharing
  - Property contact requests
  - Page view tracking
  - Tour requests
  - Request inquiries
- **Property Privacy & Access**
  - Privacy level checking
  - Listing page access management
  - Document vault listing page access
  - User access verification
- **Agent Management**
  - Agent retrieval by username
  - Child site agents
  - Agent listing
- **Azure Search Integration**
  - Property indexing
  - User indexing
  - Search functionality

**Database Tables Owned:**
- `Property`, `PropertyAddress`, `PropertyFinancialDetails`
- `PropertyAgents`, `PropertyHighlights`, `PropertyImage`
- `PropertyPhysicalDetails`, `PropertyTenancy`
- `FavoriteProperty`, `PropertyPageView`, `TourRequest`
- `ListingPageAccess`, `DocumentVaultListingPageAccess`
- `UserNotifications`, `PropertyListingSetting`
- `UserLicense`, `TeamSubCategory`, `UserTeamCategories`
- Write access to `Users`, `UserAddressDetails`, `UserContactMapping` (AuthService is primary owner)

**API Endpoints:**
- `GET /api/v1/properties` - Search properties
- `GET /api/v1/properties/{id}` - Get property by ID
- `POST /api/v1/properties/favorite` - Add favorite
- `POST /api/v1/properties/share-property` - Share property
- `POST /api/v1/properties/contact-property` - Contact property
- `POST /api/v1/properties/page-view` - Track page view
- `POST /api/v1/property-privacy/check` - Check privacy level
- `POST /api/v1/user-access/check` - Check user access
- `GET /api/v1/agents` - Get agents
- `POST /api/v1/index/properties` - Index properties to Azure Search
- `POST /api/v1/index/users` - Index users to Azure Search

### ✅ What's Been Done

1. **Property Management**
   - Property CRUD operations
   - Property search with advanced filtering
   - Property details retrieval
   - Property listing settings

2. **Property Interactions**
   - Favorites functionality
   - Property sharing
   - Contact requests
   - Page view tracking
   - Tour requests

3. **Privacy & Access Control**
   - Privacy level checking
   - Listing page access management
   - Document vault access management
   - User access verification

4. **Agent Management**
   - Agent retrieval endpoints
   - Child site agent support

5. **Azure Search Integration**
   - Property indexing service
   - User indexing service
   - Search functionality

6. **Infrastructure**
   - Azure Key Vault integration
   - Database connectivity verification
   - Health checks (including AuthService dependency check)
   - Swagger documentation
   - CORS configuration
   - Correlation ID tracking
   - EF Core entity configurations aligned with `datum_api` schema

7. **Configuration**
   - Staging and production `appsettings.json` files
   - Inter-service communication URLs configured
   - VS Code launch settings

8. **EF Core Fixes**
   - Fixed `PropertyHighlights` navigation property conflicts
   - Fixed `PropertyAgentNotification` table sharing issue (using `ToView()`)
   - Aligned entity configurations with database schema

### 🔄 Currently Working On

1. **EF Core Configuration**
   - Fixed entity relationship issues
   - Aligned table names and column names with `datum_api`
   - Fixed data type mismatches

2. **Multi-Tenancy**
   - **Note**: PropertyService does **not yet** use the shared tenant resolution middleware
   - Currently uses `configurationId` in body/query parameters and headers
   - Needs migration to `X-Activation-Key` + `X-Site-URL` headers

### 📋 Will Work On

1. **Tenant Resolution Migration**
   - Integrate shared tenant resolution middleware
   - Replace `configurationId` parameter usage with header-based resolution
   - Update API documentation

2. **Event-Driven Architecture Integration**
   - Create read models for `Configuration` and `User` data
   - Create event handlers for Configuration and User events from AuthService
   - Remove direct database writes to shared tables (`Users`, `UserAddressDetails`, `UserContactMapping`)
   - Publish Property events (Created, Updated, Viewed) for other services

3. **Database Independence**
   - Migrate to database-per-service pattern
   - Use events for cross-service data synchronization
   - Remove direct database dependencies

---

## 📝 ContentService

### Features & Responsibilities

**Core Features:**
- **Insights/Blog Content**
  - Insight listing and retrieval
  - Featured insights
  - Insight page tracking
  - Insight document tracking
  - Insight sharing (email)
  - Insight page access management
- **Newsletter Management**
  - Newsletter subscription
  - Newsletter management
- **Contact Forms**
  - Contact form submission
  - Contact form management
- **Static Data**
  - Countries, States, Cities
  - Companies
  - Building classes, Lease categories
  - Industry roles, Investor types, Broker types
  - Listing statuses, Property conditions
  - Exchange statuses, Space needs
  - And many more lookup tables

**Database Tables Owned:**
- `WPPosts` (insights content)
- `InsightPageTracking`, `InsightPageAccess`, `InsightDocumentTracking`
- `InsightsPageTrackHistory`
- `Newsletters`, `ContactFormSubmissions`
- Static/lookup data tables: `ExchangeStatus`, `IndustryRole`, `Countries`, `States`
- `Companies`, `BuildingClass`, `LeaseCategory`, `ListingStatus`
- `PropertyCondition`, `SpaceNeeds`, and many more

**API Endpoints:**
- `GET /api/v1/insights` - Get insight listing
- `GET /api/v1/insights/{id}` - Get insight by ID
- `POST /api/v1/insights/track-page-view` - Track page view
- `POST /api/v1/insights/share-email` - Share insight via email
- `POST /api/v1/newsletter/subscribe` - Subscribe to newsletter
- `POST /api/v1/contact-form/submit` - Submit contact form
- `GET /api/v1/common/static-data` - Get static data
- `POST /api/v1/common/region-criteria` - Get state/city by region
- `GET /api/v1/configuration/{id}` - Get configuration (via AuthService)

### ✅ What's Been Done

1. **Insights Management**
   - Insight listing with pagination and filtering
   - Featured insights
   - Insight page tracking
   - Insight document tracking
   - Insight sharing via email
   - Insight page access management

2. **Newsletter & Contact Forms**
   - Newsletter subscription
   - Contact form submission

3. **Static Data**
   - Comprehensive static data endpoints
   - All lookup tables exposed via API
   - Region-based state/city queries

4. **Multi-Tenancy**
   - **Integrated shared tenant resolution middleware**
   - Supports `X-Activation-Key` + `X-Site-URL` headers
   - Cached tenant resolution service
   - Secure tenant resolution with input validation

5. **Infrastructure**
   - Azure Key Vault integration
   - Database connectivity verification
   - Health checks (including AuthService dependency check)
   - Swagger documentation
   - CORS configuration
   - Correlation ID tracking
   - EF Core `IDbContextFactory` for concurrent queries
   - `.AsNoTracking()` for read-only queries

6. **Database Schema Alignment**
   - Fixed all table names to match `datum_api` (singular vs plural)
   - Fixed column name mismatches (`Name` vs `Description`, `Active` vs `IsActive`)
   - Fixed data type mismatches (Int16 vs Int32)
   - Removed non-existent columns (`Active`, `CountryId`, `StageStatusId`)
   - Fixed LINQ translation issues with computed properties

7. **Configuration**
   - Staging and production `appsettings.json` files
   - Inter-service communication URLs configured
   - VS Code launch settings
   - Request size limits configured

8. **Security Fixes**
   - Input validation for tenant resolution
   - Secure cache key generation
   - HttpContext.Items tampering protection
   - Sensitive data masking in logs
   - Request size limits

### 🔄 Currently Working On

1. **Database Schema Alignment**
   - Continuously fixing EF Core entity configurations
   - Ensuring all queries use mapped database columns
   - Fixing data type mismatches

### 📋 Will Work On

1. **Event-Driven Architecture Integration**
   - Create read models for `Configuration` data
   - Create event handlers for Configuration events from AuthService
   - Publish Insight events (Created, Updated, Viewed) for other services

2. **Database Independence**
   - Migrate to database-per-service pattern
   - Use events for cross-service data synchronization
   - Remove direct database dependencies

---

## 📄 DocumentService

### Features & Responsibilities

**Core Features:**
- **Document Vault Management**
  - Document vault structure retrieval
  - User access status checking
  - NDA status checking
  - Document download tracking
  - Document access history
- **Agreement Management**
  - Agreement retrieval
  - Agreement signing
  - Access request management
  - Agreement blob validation
- **PDF Processing**
  - PDF extraction (property data extraction from PDFs)
  - PDF service integration
- **Maintenance**
  - Temp file cleanup

**Database Tables Owned:**
- `DatumDirectory`, `DatumDirectoryFile`
- `DocumentVault`, `DocumentVaultOMAccess`, `DocumentVaultOMAccessHistory`
- `NDATracker`, `WPOsdUserPropertiesRelations`

**API Endpoints:**
- `GET /api/v1/document-vault/structure` - Get vault structure
- `GET /api/v1/document-vault/user-access-status` - Check user access
- `GET /api/v1/document-vault/nda-status` - Check NDA status
- `GET /api/v1/document-vault/downloads` - Get document downloads
- `GET /api/v1/agreement/{id}` - Get agreement
- `POST /api/v1/agreement/sign` - Sign agreement
- `GET /api/v1/agreement/access-requests` - Get access requests
- `POST /api/v1/agreement/validate-blobs` - Validate agreement blobs
- `POST /api/v1/pdf/extract` - Extract property data from PDF
- `POST /api/v1/maintenance/cleanup-temp-files` - Cleanup temp files

### ✅ What's Been Done

1. **Document Vault**
   - Document vault structure retrieval
   - User access status checking
   - NDA status checking
   - Document download tracking

2. **Agreement Management**
   - Agreement retrieval
   - Agreement signing
   - Access request management
   - Agreement blob validation

3. **PDF Processing**
   - PDF extraction service
   - Property data extraction from PDFs

4. **Infrastructure**
   - Azure Key Vault integration
   - Database connectivity verification
   - Health checks
   - Swagger documentation
   - CORS configuration
   - Correlation ID tracking
   - JWT authentication via AuthService

5. **Configuration**
   - Staging and production `appsettings.json` files
   - Inter-service communication URLs configured
   - VS Code launch settings

### 🔄 Currently Working On

Nothing specific - service is stable.

### 📋 Will Work On

1. **Event-Driven Architecture Integration**
   - Create read models for `Configuration` and `User` data if needed
   - Create event handlers for Configuration and User events from AuthService
   - Publish Document events (Created, Accessed, Downloaded) for other services

2. **Database Independence**
   - Migrate to database-per-service pattern
   - Use events for cross-service data synchronization
   - Remove direct database dependencies

---

## 🔑 ApiKeyService

### Features & Responsibilities

**Core Features:**
- **API Key Management**
  - API key creation (cryptographically secure)
  - API key retrieval and listing
  - API key rotation
  - API key revocation
  - API key validation
  - API key usage tracking
- **Scope-Based Authorization**
  - Scope definitions management
  - Scope actions management
  - Scope resources management
  - Dynamic scope mapping to endpoints
  - Fine-grained permissions (`read:properties`, `write:users`, etc.)
  - Admin wildcard scopes (`admin:*`, `admin:properties`)

**Database Tables Owned:**
- `ApiKeys`
- `ScopeActions`, `ScopeResources`
- `ScopeDefinitions`, `EndpointScopeMappings`

**API Endpoints:**
- `POST /api/v1/apikeys` - Create API key
- `GET /api/v1/apikeys` - List API keys
- `GET /api/v1/apikeys/{id}` - Get API key by ID
- `POST /api/v1/apikeys/{id}/revoke` - Revoke API key
- `POST /api/v1/apikeys/{id}/rotate` - Rotate API key
- `POST /api/v1/apikeys/validate` - Validate API key
- `POST /api/v1/apikeys/validate-request` - Validate API key for request
- `POST /api/v1/scopes` - Create scope
- `GET /api/v1/scopes` - List scopes
- `POST /api/v1/scope-actions` - Create scope action
- `GET /api/v1/scope-actions` - List scope actions
- `GET /api/v1/scope-actions/{id}` - Get scope action by ID
- `POST /api/v1/scope-resources` - Create scope resource
- `GET /api/v1/scope-resources` - List scope resources
- `GET /api/v1/scope-resources/{id}` - Get scope resource by ID
- `POST /api/v1/endpoint-mappings` - Create endpoint mapping
- `GET /api/v1/endpoint-mappings` - List endpoint mappings

### ✅ What's Been Done

1. **API Key Management**
   - Secure API key generation (cryptographically secure)
   - Argon2id password hashing (OWASP recommended)
   - API key rotation
   - API key revocation
   - API key validation with caching
   - Usage tracking

2. **Scope-Based Authorization**
   - Scope definitions, actions, and resources management
   - Dynamic endpoint-to-scope mapping
   - Fine-grained permissions
   - Admin wildcard scopes
   - Resource-level admin scopes

3. **Authentication & Authorization**
   - API key authentication handler
   - Dynamic scope authorization handler
   - JWT Bearer authentication (optional, via AuthService)
   - Dual authentication support (API Key + JWT)

4. **Infrastructure**
   - Azure Key Vault integration
   - Database connectivity verification
   - Health checks
   - Swagger documentation
   - CORS configuration
   - Correlation ID tracking
   - In-memory caching for validation
   - Request coalescing for hash computation

5. **Configuration**
   - Staging and production `appsettings.json` files
   - Inter-service communication URLs configured
   - VS Code launch settings

6. **Documentation**
   - Comprehensive README
   - Architecture documentation
   - QA testing guide
   - Validation architecture guide

### 🔄 Currently Working On

Nothing specific - service is stable and production-ready.

### 📋 Will Work On

1. **Event-Driven Architecture Integration**
   - Publish API key events (Created, Rotated, Revoked) for other services
   - Create event handlers if needed for cross-service integration

2. **Database Independence**
   - Migrate to database-per-service pattern
   - Use events for cross-service data synchronization

---

## 🏗️ Shared Infrastructure

### Datum.Shared.Api

**Features:**
- **Authentication**
  - JWT Bearer authentication handler (validates tokens via AuthService)
  - API Key authentication handler
  - Shared authentication extension methods
- **Tenant Resolution**
  - Shared tenant resolution middleware
  - Tenant resolution service (calls AuthService)
  - Cached tenant resolution service
  - Input validation for tenant resolution headers
- **Correlation ID**
  - Correlation ID middleware
  - Correlation ID provider
- **Health Checks**
  - AuthService health check
  - Database health checks
- **Configuration**
  - Microservices configuration models

### Datum.Shared.Application

**Features:**
- Domain event notifications (MediatR)
- Pagination models

### Datum.Shared.Behaviors

**Features:**
- Validation behavior (FluentValidation)
- Logging behavior
- Shared behavior registration

### Datum.Shared.Domain

**Features:**
- Domain event interfaces (`IDomainEvent`, `IDomainEventDispatcher`)
- Aggregate root base class
- Auditing interfaces

### Datum.Shared.Infrastructure

**Features:**
- Domain event dispatcher (MediatR-based)
- **Message Bus** (In Progress)
  - `IIntegrationEvent` interface
  - `IMessageBus` interface
  - `AzureServiceBusMessageBus` implementation
  - `IntegrationEventPublisher` (MediatR handler)

### Datum.Shared.KeyVault

**Features:**
- Azure Key Vault configuration provider
- Shared Key Vault extension methods

### Datum.Shared.Caching

**Features:**
- Caching abstractions and implementations

---

## 📊 Overall Architecture Status

### ✅ Completed

1. **Microservices Foundation**
   - 5 microservices created (AuthService, PropertyService, ContentService, DocumentService, ApiKeyService)
   - Clean Architecture with DDD + CQRS patterns
   - MediatR for CQRS implementation
   - FluentValidation for input validation

2. **Authentication & Authorization**
   - JWT authentication via AuthService
   - API Key authentication
   - Shared authentication handlers
   - Scope-based authorization

3. **Multi-Tenancy**
   - Shared tenant resolution middleware
   - Header-based tenant resolution (`X-Activation-Key` + `X-Site-URL`)
   - Cached tenant resolution
   - Input validation and security fixes

4. **Database Integration**
   - EF Core entity configurations
   - Database schema alignment with `datum_api`
   - Database connectivity verification
   - Health checks

5. **Infrastructure**
   - Azure Key Vault integration (all services use `datum-keyvault-staging`)
   - Inter-service communication configuration
   - Staging and production `appsettings.json` files
   - VS Code launch settings
   - Swagger documentation
   - CORS configuration
   - Correlation ID tracking

6. **API Documentation**
   - API documentation created (though some files may have been deleted)
   - Postman-ready examples
   - API categorization (Multi-Tenant, Open, JWT Auth, API Key Auth)

7. **Security**
   - Input validation
   - Secure cache key generation
   - HttpContext.Items tampering protection
   - Sensitive data masking in logs
   - Request size limits

### 🔄 In Progress

1. **Event-Driven Architecture**
   - Message bus infrastructure created
   - Integration event interfaces defined
   - Azure Service Bus implementation created
   - **Status**: Infrastructure ready, but not yet integrated into services
   - **Next Steps**: Create integration events, publish from services, create event handlers

2. **Database Schema Alignment**
   - Continuously fixing EF Core entity configurations
   - Ensuring all queries use mapped database columns
   - Fixing data type mismatches

### 📋 Planned Work

1. **Event-Driven Architecture Integration**
   - Create integration events for Configuration (Created, Updated, Deleted)
   - Create integration events for User (Created, Updated, StatusChanged)
   - Create integration events for Property (Created, Updated, Viewed)
   - Create integration events for Insight (Created, Updated, Viewed)
   - Create integration events for Document (Created, Accessed, Downloaded)
   - Create integration events for API Key (Created, Rotated, Revoked)
   - Publish events from services when data changes
   - Create read models/caches in consuming services
   - Create event handlers in consuming services
   - Register message bus services in all microservices
   - Configure Azure Service Bus connection

2. **Database Independence**
   - Migrate to database-per-service pattern
   - Remove direct database dependencies between services
   - Use events for cross-service data synchronization
   - Implement eventual consistency patterns

3. **Tenant Resolution Migration**
   - Migrate PropertyService to use shared tenant resolution middleware
   - Replace `configurationId` parameter usage with header-based resolution
   - Update API documentation

4. **Additional Features**
   - Complete HashId service implementation in ContentService
   - Add more comprehensive error handling
   - Add rate limiting
   - Add request/response logging
   - Add distributed tracing

---

## 🎯 Key Architectural Decisions

1. **Shared Database (Current State)**
   - All microservices connect to the same `datum_api` database
   - Connection string from Azure Key Vault
   - Migrations managed by `datum_api` (not microservices)

2. **Database Per Service (Target State)**
   - Each microservice will have its own database
   - Cross-service communication via events
   - Eventual consistency

3. **CQRS + Event-Driven Architecture**
   - Commands for write operations
   - Queries for read operations
   - Domain events for in-process communication
   - Integration events for cross-service communication
   - Message bus (Azure Service Bus) for integration events

4. **Multi-Tenancy**
   - Header-based tenant resolution (`X-Activation-Key` + `X-Site-URL`)
   - Cached tenant resolution
   - Shared middleware in `Datum.Shared.Api`

5. **Authentication**
   - JWT authentication via AuthService (shared handler)
   - API Key authentication (ApiKeyService)
   - Dual authentication support where needed

---

## 📝 Notes

- **MediatR**: All services use standard open-source MediatR (Version 14.0.0), not LuckyPennySoftware version
- **Key Vault**: All services use `datum-keyvault-staging` for development and staging
- **Database**: All services share the same `datum_api` database (target: database-per-service)
- **Migrations**: Database migrations are managed by `datum_api`, not by microservices
- **API Documentation**: Some API documentation files may have been deleted, but the structure is in place

---

## 🔗 Related Documentation

- API Documentation: `Microservices/docs/api/` (if files exist)
- Database Table Ownership: (documentation may have been deleted)
- CQRS + Event-Driven Architecture Analysis: (documentation may have been deleted)
- Infrastructure: `Microservices/Infrastructure/`
- Shared Packages: `Microservices/Shared/`

