# Azure Key Vault and App Service Troubleshooting

## Error: DefaultAzureCredential failed / ManagedIdentityCredential unavailable

If the app logs:

```
WARNING: Failed to configure Azure Key Vault: DefaultAzureCredential failed to retrieve a token...
ManagedIdentityCredential authentication unavailable. No response received from the managed identity endpoint.
Connection refused (169.254.169.254:80)
...
Connection string 'DefaultConnection' is not configured.
```

the app cannot authenticate to Azure Key Vault, so secrets (e.g. `ConnectionStrings:DefaultConnection`) are not loaded and the app fails.

---

## Fix 1: Use Managed Identity (recommended on Azure App Service)

The app uses **DefaultAzureCredential**, which on Azure App Service should use **System-assigned managed identity**. If that fails, fix identity and Key Vault access.

### 1.1 Enable System-assigned managed identity

1. Azure Portal → your **App Service** (e.g. `appsvc-micsvc-auth-dev`) → **Identity**.
2. **System assigned** tab → **Status** = **On** → **Save**.
3. Note the **Object (principal) ID** (you’ll use it for Key Vault).

If you deploy with the repo Bicep under `Microservices/Infrastructure/bicep/`, the App Service is already created with `identity: { type: 'SystemAssigned' }`. If the app was created by other means, enable it as above.

### 1.2 Grant the App Service access to the Key Vault

Use the **same** Key Vault that your app is configured with (e.g. `KeyVault:Uri` in appsettings or `KeyVault__Uri` in App Service configuration). For the shared vault this is usually `datum-keyvault-<env>`.

**Option A – RBAC (recommended)**

1. Key Vault → **Access control (IAM)** → **Add** → **Add role assignment**.
2. Role: **Key Vault Secrets User** (or **Key Vault Administrator** if you need full access).
3. **Assign access to**: **User, group, or service principal** → **+ Select members**.
4. Search by the App Service name (e.g. `appsvc-micsvc-auth-dev`) and select the **managed identity** (same as the App Service name).
5. **Save**.

**Option B – Access policies (legacy)**

1. Key Vault → **Access policies** → **+ Create**.
2. **Secret permissions**: Get, List.
3. **Select principal**: search for the App Service name and select its managed identity.
4. **Create** → **Save**.

After this, restart the App Service and try again. Managed Identity should then get a token from the IMDS endpoint (169.254.169.254) and Key Vault should work.

---

## Fix 2: If the app is not running on Azure (e.g. pipeline or local container)

If the process runs **outside** Azure (e.g. on an Azure DevOps build agent or in a container that doesn’t have IMDS), Managed Identity is not available. Then use one of:

### 2.1 Service principal (environment variables)

Set these **Application settings** (or environment variables) for the process:

- `AZURE_TENANT_ID`
- `AZURE_CLIENT_ID`
- `AZURE_CLIENT_SECRET`

Create an Azure AD app registration and grant that app **Key Vault Secrets User** (or an access policy) on the vault. This is typically used for CI or containers not on Azure.

### 2.2 Disable Key Vault and provide secrets via App Service settings

If you don’t need Key Vault (e.g. dev/test):

1. App Service → **Configuration** → **Application settings**.
2. Add:
   - `KeyVault__Enabled` = `false`
   - `ConnectionStrings__DefaultConnection` = `<your SQL connection string>`
   - Any other settings the app expects from Key Vault (e.g. `Authentication__JwtKey` for AuthService).
3. Save and restart.

The app will not call Key Vault and will use these values instead.

---

## Fix 3: Ensure Key Vault URI is set on App Service

The app reads **KeyVault:Uri** (from env: `KeyVault__Uri`). If this is missing, the extension skips Key Vault and no secrets are loaded.

- When deploying with the repo Bicep, the App Service gets `KeyVault__Uri` = shared Key Vault URI.
- If you created the App Service manually, add an Application setting:
  - Name: `KeyVault__Uri`
  - Value: `https://<your-keyvault-name>.vault.azure.net/` (e.g. `https://datum-keyvault-dev.vault.azure.net/`).

Use the vault that contains your secrets and for which the App Service identity has access.

---

## Required secrets in Key Vault (AuthService)

For AuthService to start when using Key Vault, the vault must contain at least:

| Secret name in Key Vault       | Config key used by app        | Purpose            |
|--------------------------------|-------------------------------|--------------------|
| `ConnectionStrings--DefaultConnection` | `ConnectionStrings:DefaultConnection` | SQL Server connection |
| `Authentication--JwtKey`        | `Authentication:JwtKey`       | JWT signing key    |

Use double dash `--` in Key Vault secret names so they map to `:` in configuration.

---

## Summary checklist

- [ ] App Service has **System-assigned managed identity** = **On**.
- [ ] That identity has **Key Vault Secrets User** (or access policy) on the vault used by the app.
- [ ] App has **KeyVault__Uri** set to that vault (e.g. `https://datum-keyvault-dev.vault.azure.net/`).
- [ ] Vault contains `ConnectionStrings--DefaultConnection` (and any other required secrets).
- [ ] If not using Key Vault: set **KeyVault__Enabled** = **false** and **ConnectionStrings__DefaultConnection** (and other secrets) in App Service Configuration.

After changes, restart the App Service and check logs again. If Managed Identity still fails with “Connection refused (169.254.169.254)”, confirm the app is actually running on the App Service (and not in a build agent or a container without IMDS access).
