# Microservice Table Ownership

This document maps every database table (in the shared `datum_api` database) to the microservice that **owns** it — i.e., is the authoritative writer and schema authority for that table.

> **Current State:** All microservices share the same `datum_api` database.
> **Target State:** Database-per-service, with cross-service data exchanged via integration events (Azure Service Bus).
> Tables marked ⚠️ are currently shared (read **or** write) between more than one service and are candidates for refactoring under the target architecture.

---

## Ownership Summary

| Table | Primary Owner | Also Accessed By | Notes |
|-------|--------------|-----------------|-------|
| `Users` | AuthService | PropertyService ⚠️ | PropertyService currently writes user data directly |
| `UserAddressDetails` | AuthService | PropertyService ⚠️ | PropertyService currently writes address data directly |
| `UserContactMapping` | AuthService | PropertyService ⚠️ | PropertyService currently writes contact data directly |
| `Configurations` | AuthService | ContentService, PropertyService, DocumentService (read) | Tenant configuration; other services resolve via AuthService API |
| `UserRefreshTokens` | AuthService | — | |
| `UserOtpCheck` | AuthService | — | |
| `UserOtpCheckHistory` | AuthService | — | |
| `EmailOtpVerification` | AuthService | — | |
| `UserVerification` | AuthService | — | |
| `PasswordResets` | AuthService | — | |
| `AspNetUsers` | AuthService | — | ASP.NET Core Identity |
| `AspNetRoles` | AuthService | — | ASP.NET Core Identity |
| `AspNetUserRoles` | AuthService | — | ASP.NET Core Identity |
| `AspNetUserClaims` | AuthService | — | ASP.NET Core Identity |
| `AspNetUserLogins` | AuthService | — | ASP.NET Core Identity |
| `AspNetRoleClaims` | AuthService | — | ASP.NET Core Identity |
| `AspNetUserTokens` | AuthService | — | ASP.NET Core Identity |
| `Property` | PropertyService | — | |
| `PropertyAddress` | PropertyService | — | |
| `PropertyFinancialDetails` | PropertyService | — | |
| `PropertyAgents` | PropertyService | — | |
| `PropertyHighlights` | PropertyService | — | |
| `PropertyImage` | PropertyService | — | |
| `PropertyPhysicalDetails` | PropertyService | — | |
| `PropertyTenancy` | PropertyService | — | |
| `FavoriteProperty` | PropertyService | — | |
| `PropertyPageView` | PropertyService | — | |
| `TourRequest` | PropertyService | — | |
| `ListingPageAccess` | PropertyService | — | |
| `DocumentVaultListingPageAccess` | PropertyService | DocumentService (read) ⚠️ | Access control for document vault links |
| `UserNotifications` | PropertyService | — | |
| `PropertyListingSetting` | PropertyService | — | |
| `UserLicense` | PropertyService | — | |
| `TeamSubCategory` | PropertyService | — | |
| `UserTeamCategories` | PropertyService | — | |
| `WPPosts` | ContentService | — | Insights / blog content |
| `InsightPageTracking` | ContentService | — | |
| `InsightDocumentTracking` | ContentService | — | |
| `InsightPageAccess` | ContentService | — | |
| `InsightsPageTrackHistory` | ContentService | — | |
| `Newsletters` | ContentService | — | |
| `ContactFormSubmissions` | ContentService | — | |
| `ExchangeStatus` | ContentService | — | Lookup / static data |
| `IndustryRole` | ContentService | — | Lookup / static data |
| `BrokerType` | ContentService | — | Lookup / static data |
| `InvestorType` | ContentService | — | Lookup / static data |
| `SpaceNeeds` | ContentService | — | Lookup / static data |
| `Countries` | ContentService | CompanyEnrichment (read) ⚠️ | Lookup / static data |
| `States` | ContentService | — | Lookup / static data |
| `Companies` | ContentService | CompanyEnrichment ⚠️ | CompanyEnrichment is target owner under database-per-service |
| `ListingStatus` | ContentService | — | Lookup / static data |
| `BuildingClass` | ContentService | — | Lookup / static data |
| `LeaseCategory` | ContentService | — | Lookup / static data |
| `LeaseListingType` | ContentService | — | Lookup / static data |
| `RateTimePeriod` | ContentService | — | Lookup / static data |
| `PropertyCondition` | ContentService | — | Lookup / static data |
| `AcquisitionCriteriaType` | ContentService | — | Lookup / static data |
| `AcquisitionCriteriaSubType` | ContentService | — | Lookup / static data |
| `PreferredModule` | ContentService | — | Lookup / static data |
| `DatumDirectory` | DocumentService | — | |
| `DatumDirectoryFile` | DocumentService | — | |
| `DocumentVaultOMAccess` | DocumentService | — | |
| `DocumentVaultOMAccessHistory` | DocumentService | — | |
| `NDATracker` | DocumentService | — | Agreement / NDA records |
| `WPOsdUserPropertiesRelations` | DocumentService | — | |
| `ApiKeys` | ApiKeyService | — | |
| `ScopeDefinitions` | ApiKeyService | — | |
| `ScopeActions` | ApiKeyService | — | |
| `ScopeResources` | ApiKeyService | — | |
| `EndpointScopeMappings` | ApiKeyService | — | |

---

## Per-Service Detail

### AuthService

**Database context:** `AuthDbContext` (extends `IdentityDbContext<User>`)

| Table | Entity Class | Config File |
|-------|-------------|-------------|
| `Users` | `User` | `UserEntityConfiguration.cs` |
| `UserAddressDetails` | `UserAddressDetails` | `UserAddressDetailsEntityConfiguration.cs` |
| `UserContactMapping` | `UserContactMapping` | `UserContactMappingEntityConfiguration.cs` |
| `Configurations` | `Configuration` | `ConfigurationEntityConfiguration.cs` |
| `UserRefreshTokens` | `AuthToken` | `AuthTokenEntityConfiguration.cs` |
| `UserOtpCheck` | `UserOtpCheck` | — |
| `UserOtpCheckHistory` | `UserOtpCheckHistory` | — |
| `EmailOtpVerification` | `EmailOtpVerification` | — |
| `UserVerification` | `UserVerification` | — |
| `PasswordResets` | `PasswordReset` | — |
| `AspNetRoles` | `IdentityRole<int>` | `IdentityTablesConfiguration.cs` |
| `AspNetUserRoles` | `IdentityUserRole<int>` | `IdentityTablesConfiguration.cs` |
| `AspNetUserClaims` | `IdentityUserClaim<int>` | `IdentityTablesConfiguration.cs` |
| `AspNetUserLogins` | `IdentityUserLogin<int>` | `IdentityTablesConfiguration.cs` |
| `AspNetRoleClaims` | `IdentityRoleClaim<int>` | `IdentityTablesConfiguration.cs` |
| `AspNetUserTokens` | `IdentityUserToken<int>` | `IdentityTablesConfiguration.cs` |

---

### PropertyService

**Database context:** `PropertyServiceDbContext`

| Table | Entity Class | Notes |
|-------|-------------|-------|
| `Property` | `Property` | |
| `PropertyAddress` | `PropertyAddress` | |
| `PropertyFinancialDetails` | `PropertyFinancialDetails` | |
| `PropertyAgents` | `PropertyAgent` | |
| `PropertyHighlights` | `PropertyHighlights` | |
| `PropertyImage` | `PropertyImage` | |
| `PropertyPhysicalDetails` | `PropertyPhysicalDetails` | |
| `PropertyTenancy` | `PropertyTenancy` | |
| `FavoriteProperty` | `FavoriteProperty` | |
| `PropertyPageView` | `PropertyPageView` | |
| `TourRequest` | `TourRequest` | |
| `ListingPageAccess` | `ListingPageAccess` | |
| `DocumentVaultListingPageAccess` | `DocumentVaultListingPageAccess` | Also read by DocumentService |
| `UserNotifications` | `UserNotification` | |
| `PropertyListingSetting` | `PropertyListingSetting` | |
| `UserLicense` | `UserLicense` | |
| `TeamSubCategory` | `TeamSubCategory` | |
| `UserTeamCategories` | `UserTeamCategory` | |
| `Users` ⚠️ | `User` (read model) | AuthService is primary owner |
| `UserAddressDetails` ⚠️ | — | AuthService is primary owner |
| `UserContactMapping` ⚠️ | — | AuthService is primary owner |

---

### ContentService

**Database context:** `ContentServiceDbContext`

| Table | Entity Class | Category |
|-------|-------------|----------|
| `WPPosts` | `Insight` | Insights / blog content |
| `InsightPageTracking` | `InsightPageTracking` | Insights |
| `InsightDocumentTracking` | `InsightDocumentTracking` | Insights |
| `InsightPageAccess` | `InsightPageAccess` | Insights |
| `InsightsPageTrackHistory` | `InsightsPageTrackHistory` | Insights |
| `Newsletters` | `Newsletter` | Newsletter |
| `ContactFormSubmissions` | `ContactFormSubmission` | Contact forms |
| `ExchangeStatus` | `ExchangeStatus` | Lookup / static |
| `IndustryRole` | `IndustryRole` | Lookup / static |
| `BrokerType` | `BrokerType` | Lookup / static |
| `InvestorType` | `InvestorType` | Lookup / static |
| `SpaceNeeds` | `SpaceNeeds` | Lookup / static |
| `Countries` | `Country` | Lookup / static |
| `States` | `State` | Lookup / static |
| `Companies` | `Company` | Lookup / static ⚠️ CompanyEnrichment target owner |
| `ListingStatus` | `ListingStatus` | Lookup / static |
| `BuildingClass` | `BuildingClass` | Lookup / static |
| `LeaseCategory` | `LeaseCategory` | Lookup / static |
| `LeaseListingType` | `LeaseListingType` | Lookup / static |
| `RateTimePeriod` | `RateTimePeriod` | Lookup / static |
| `PropertyCondition` | `PropertyCondition` | Lookup / static |
| `AcquisitionCriteriaType` | `AcquisitionCriteriaType` | Lookup / static |
| `AcquisitionCriteriaSubType` | `AcquisitionCriteriaSubType` | Lookup / static |
| `PreferredModule` | `PreferredModule` | Lookup / static |

---

### DocumentService

**Database context:** `DocumentServiceDbContext`

| Table | Entity Class | Notes |
|-------|-------------|-------|
| `DatumDirectory` | `DocumentDirectory` | Vault folder structure |
| `DatumDirectoryFile` | `DirectoryFile` | Files within vault folders |
| `DocumentVaultOMAccess` | `DocumentOMAccess` | |
| `DocumentVaultOMAccessHistory` | `DocumentOMAccessHistory` | |
| `NDATracker` | `Agreement` | NDA / agreement signing records |
| `WPOsdUserPropertiesRelations` | `UserPropertyRelationship` | |

---

### ApiKeyService

**Database context:** `ApiKeyServiceDbContext`

| Table | Entity Class | Notes |
|-------|-------------|-------|
| `ApiKeys` | `ApiKey` | Hashed keys (Argon2id), scopes stored as JSON array |
| `ScopeDefinitions` | `ScopeDefinition` | Composite of action + resource |
| `ScopeActions` | `ScopeAction` | Verb-like action descriptors |
| `ScopeResources` | `ScopeResource` | Resource descriptors |
| `EndpointScopeMappings` | `EndpointScopeMapping` | Route → required scope |

---

### CompanyEnrichment

**Database context:** `CompanyEnrichmentDbContext`

| Table | Entity Class | Notes |
|-------|-------------|-------|
| `Companies` | `Company` | Enriched company data (target owner under DB-per-service) |

> **Note:** `Companies` is currently also mapped in ContentService as a lookup/static data table. Under the database-per-service target architecture, CompanyEnrichment becomes the authoritative owner and ContentService will consume company data via integration events or a dedicated API call.

---

## Shared / Cross-Service Access (⚠️ Requires Refactoring)

The following cross-service table access patterns must be resolved as part of the Event-Driven Architecture and Database Independence milestones:

| Table | Current Owners | Target Resolution |
|-------|---------------|------------------|
| `Users` | AuthService (primary), PropertyService (write) | PropertyService reads from AuthService API or event-sourced read model |
| `UserAddressDetails` | AuthService (primary), PropertyService (write) | Same as `Users` |
| `UserContactMapping` | AuthService (primary), PropertyService (write) | Same as `Users` |
| `Companies` | ContentService (lookup), CompanyEnrichment (enrichment) | CompanyEnrichment becomes primary owner; ContentService reads via API or event |
| `DocumentVaultListingPageAccess` | PropertyService (write), DocumentService (read) | DocumentService reads access rules from PropertyService API or event-sourced read model |

---

## Related Documentation

- [Microservices Summary](./MICROSERVICES_SUMMARY.md) — per-service feature overview and roadmap
- [API Documentation](./api/) — per-service API endpoint reference
- Architecture decisions are recorded in the **Key Architectural Decisions** section of `MICROSERVICES_SUMMARY.md`
