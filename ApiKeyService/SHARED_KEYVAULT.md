# Shared Key Vault Architecture

## Overview

The microservices architecture uses a **hybrid Key Vault approach**:
- **Shared Key Vault** (`kv-micsvc-shared-{environment}`): Contains secrets shared across all microservices
- **Service-Specific Key Vaults** (`kv-micsvc-{service}-{environment}`): Contains secrets specific to each microservice

## Architecture

```
┌─────────────────────────────────────────────────────────┐
│           Shared Key Vault (kv-micsvc-shared-*)         │
│  ┌───────────────────────────────────────────────────┐ │
│  │ • Database Connection Strings                      │ │
│  │ • Application Insights Connection String           │ │
│  │ • New Relic License Key                            │ │
│  │ • Shared API Keys (e.g., SendGrid, Stripe)         │ │
│  │ • Cross-Service Configuration                      │ │
│  └───────────────────────────────────────────────────┘ │
└─────────────────────────────────────────────────────────┘
                        ▲
                        │
        ┌───────────────┼───────────────┐
        │               │               │
┌───────▼──────┐ ┌─────▼──────┐ ┌─────▼──────┐
│ ApiKeyService│ │AuthService  │ │PropertySvc │
│ Key Vault    │ │ Key Vault   │ │ Key Vault  │
│              │ │             │ │            │
│ • API Keys   │ │ • JWT Keys  │ │ • Property │
│ • Service    │ │ • Service    │ │   Secrets  │
│   Config     │ │   Config    │ │ • Service  │
│              │ │             │ │   Config   │
└──────────────┘ └─────────────┘ └────────────┘
```

## Secret Naming Convention

### Shared Key Vault Secrets

Use a consistent naming convention for shared secrets:

```
ConnectionStrings--{DatabaseName}
  Example: ConnectionStrings--DatumDev

ApplicationInsights--ConnectionString
  Example: ApplicationInsights--ConnectionString

NewRelic--LicenseKey
  Example: NewRelic--LicenseKey

SendGrid--ApiKey
  Example: SendGrid--ApiKey

Stripe--ApiKey
  Example: Stripe--ApiKey
```

### Service-Specific Key Vault Secrets

Use service-specific prefixes:

```
ApiKeyService--{SecretName}
  Example: ApiKeyService--HashingSalt

AuthService--{SecretName}
  Example: AuthService--JwtSigningKey
```

## Deployment Order

### 1. Deploy Shared Infrastructure (First)

Deploy the shared infrastructure that creates:
- Log Analytics Workspace
- Application Insights
- **Shared Key Vault**

```bash
# Dev
az deployment group create \
  -g rg-micsvc-dev \
  -f shared-infrastructure.bicep \
  -p shared-parameters.dev.bicepparam

# Staging
az deployment group create \
  -g rg-micsvc-staging \
  -f shared-infrastructure.bicep \
  -p shared-parameters.staging.bicepparam

# Production
az deployment group create \
  -g rg-micsvc-prod \
  -f shared-infrastructure.bicep \
  -p shared-parameters.prod.bicepparam
```

### 2. Populate Shared Key Vault Secrets

After deploying shared infrastructure, populate the shared Key Vault with common secrets:

```bash
# Database connection string
az keyvault secret set \
  --vault-name kv-micsvc-shared-dev \
  --name "ConnectionStrings--DatumDev" \
  --value "Server=..."

# Application Insights connection string
az keyvault secret set \
  --vault-name kv-micsvc-shared-dev \
  --name "ApplicationInsights--ConnectionString" \
  --value "InstrumentationKey=..."

# New Relic license key
az keyvault secret set \
  --vault-name kv-micsvc-shared-dev \
  --name "NewRelic--LicenseKey" \
  --value "your-license-key"
```

### 3. Deploy Individual Microservices

Each microservice deployment will:
- Create its own service-specific Key Vault
- Grant the App Service access to both:
  - Shared Key Vault (for common secrets)
  - Service-specific Key Vault (for service secrets)

```bash
# Deploy ApiKeyService
az deployment group create \
  -g rg-micsvc-dev \
  -f apikey-microservice.bicep \
  -p parameters.dev.bicepparam
```

## Access Control

### RBAC Roles

Both Key Vaults use **RBAC authorization** (not access policies). The App Service's managed identity is granted:

- **Key Vault Secrets User** role on both:
  - Shared Key Vault
  - Service-specific Key Vault

This allows the App Service to read secrets from both vaults.

### Network Access

- **Dev**: Both Key Vaults allow public access (for development)
- **Staging/Prod**: Both Key Vaults are locked down to APIM IP addresses only

## Application Configuration

### App Settings

Each microservice receives two Key Vault URIs in app settings:

```json
{
  "KeyVault__VaultUri": "https://kv-micsvc-apikey-dev.vault.azure.net/",
  "SharedKeyVault__VaultUri": "https://kv-micsvc-shared-dev.vault.azure.net/"
}
```

### .NET Configuration

In your application code, configure both Key Vaults:

```csharp
// Program.cs or Startup.cs
builder.Configuration.AddAzureKeyVault(
    new Uri(builder.Configuration["KeyVault__VaultUri"]!),
    new DefaultAzureCredential());

builder.Configuration.AddAzureKeyVault(
    new Uri(builder.Configuration["SharedKeyVault__VaultUri"]!),
    new DefaultAzureCredential());
```

### Secret Reference Format

Reference secrets in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DatumDev": "@Microsoft.KeyVault(SecretUri=https://kv-micsvc-shared-dev.vault.azure.net/secrets/ConnectionStrings--DatumDev/)"
  },
  "ApplicationInsights": {
    "ConnectionString": "@Microsoft.KeyVault(SecretUri=https://kv-micsvc-shared-dev.vault.azure.net/secrets/ApplicationInsights--ConnectionString/)"
  },
  "ApiKeyService": {
    "HashingSalt": "@Microsoft.KeyVault(SecretUri=https://kv-micsvc-apikey-dev.vault.azure.net/secrets/ApiKeyService--HashingSalt/)"
  }
}
```

## Benefits

### ✅ Centralized Management
- Common secrets (DB, App Insights, New Relic) managed in one place
- Easier rotation and updates

### ✅ Security Isolation
- Service-specific secrets remain isolated
- Compromise of one service doesn't expose other services' secrets

### ✅ Cost Efficiency
- Shared Key Vault reduces total number of Key Vaults
- Lower operational overhead

### ✅ Compliance
- Audit trail for shared secrets
- RBAC-based access control
- Soft delete and purge protection (prod)

## Migration Guide

### Existing Secrets

If you have existing secrets in service-specific Key Vaults that should be shared:

1. **Identify shared secrets**: Database connections, App Insights, New Relic
2. **Copy to shared Key Vault**: Use the naming convention above
3. **Update app settings**: Point to shared Key Vault references
4. **Test**: Verify services can read from shared Key Vault
5. **Remove duplicates**: Delete from service-specific Key Vaults (after verification)

### New Microservices

For new microservices:
1. Deploy shared infrastructure first (if not already deployed)
2. Deploy microservice (automatically grants access to shared Key Vault)
3. Populate service-specific secrets in service Key Vault
4. Reference shared secrets from shared Key Vault

## Troubleshooting

### App Service Cannot Read Secrets

1. **Verify RBAC role assignment**:
   ```bash
   az role assignment list \
     --scope /subscriptions/{sub-id}/resourceGroups/rg-micsvc-dev/providers/Microsoft.KeyVault/vaults/kv-micsvc-shared-dev \
     --assignee {app-service-principal-id}
   ```

2. **Check managed identity**:
   ```bash
   az webapp identity show \
     --name appsvc-micsvc-apikey-dev \
     --resource-group rg-micsvc-dev
   ```

3. **Verify Key Vault network access**:
   - Dev: Should allow public access
   - Staging/Prod: Should allow APIM IPs only

### Secret Not Found

1. **Verify secret name**: Use exact name (case-sensitive)
2. **Check Key Vault**: Ensure secret exists in correct vault
3. **Verify RBAC**: App Service has "Key Vault Secrets User" role

## Best Practices

1. **Never commit secrets**: Use Key Vault references in appsettings.json
2. **Use naming conventions**: Consistent naming makes secrets easier to find
3. **Rotate regularly**: Set up automated rotation for critical secrets
4. **Monitor access**: Enable Key Vault logging and monitoring
5. **Least privilege**: Only grant access to secrets each service needs
6. **Document secrets**: Maintain a secret inventory document

## Related Files

- `shared-infrastructure.bicep`: Creates shared Key Vault
- `apikey-microservice.bicep`: References shared Key Vault and grants access
- `shared-parameters.{env}.bicepparam`: Parameters for shared infrastructure
- `parameters.{env}.bicepparam`: Parameters for service-specific infrastructure

