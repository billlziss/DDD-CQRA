using Azure.Extensions.AspNetCore.Configuration.Secrets;
using Azure.Identity;
using Microsoft.Extensions.Configuration;

namespace Datum.Shared.KeyVault;

/// <summary>
/// Extension methods for configuring Azure Key Vault in microservices.
/// Provides a consistent pattern for Key Vault integration across all Datum microservices.
/// </summary>
public static class ConfigurationBuilderExtensions
{
    /// <summary>
    /// Adds Azure Key Vault configuration if KeyVault:Enabled is true and KeyVault:Uri is configured.
    /// Uses DefaultAzureCredential for authentication (Azure CLI locally, Managed Identity in Azure).
    /// </summary>
    /// <param name="builder">The configuration builder</param>
    /// <param name="reloadInterval">How often to reload secrets from Key Vault. Default is 12 hours.</param>
    /// <returns>The configuration builder for chaining</returns>
    public static IConfigurationBuilder AddDatumKeyVault(
        this IConfigurationBuilder builder,
        TimeSpan? reloadInterval = null)
    {
        var tempConfig = builder.Build();

        var keyVaultUri = tempConfig["KeyVault:Uri"];

        // If URI is not provided, Key Vault is automatically disabled
        if (string.IsNullOrEmpty(keyVaultUri))
        {
            Console.WriteLine("KeyVault:Uri not configured. Key Vault is disabled.");
            return builder;
        }

        // Check if Key Vault is explicitly disabled
        var keyVaultEnabled = tempConfig.GetValue<bool>("KeyVault:Enabled", defaultValue: true);
        if (!keyVaultEnabled)
        {
            Console.WriteLine("Key Vault is disabled via configuration (KeyVault:Enabled=false). Secrets will not be loaded from Key Vault.");
            return builder;
        }

        try
        {
            // Authenticate using DefaultAzureCredential:
            // - Local: Uses Azure CLI credentials (az login) or environment variables (AZURE_TENANT_ID, AZURE_CLIENT_ID, AZURE_CLIENT_SECRET)
            // - Azure: Uses Managed Identity (no credentials needed)
            // - Docker: Requires either Managed Identity, Service Principal (env vars), or Azure CLI token cache mount
            // 
            // DefaultAzureCredential tries credentials in this order:
            // 1. Environment variables (AZURE_TENANT_ID, AZURE_CLIENT_ID, AZURE_CLIENT_SECRET)
            // 2. Managed Identity (when running on Azure)
            // 3. Azure CLI (reads from ~/.azure/accessTokens.json)
            // 4. Visual Studio
            // 5. Azure PowerShell
            // 6. Others
            //
            // In Docker, Azure CLI credential works when:
            // - ~/.azure directory is mounted from host (e.g., ${USERPROFILE}/.azure:/root/.azure:rw)
            // - accessTokens.json file exists in mounted directory
            // - Token is not expired
            var credential = new DefaultAzureCredential(new DefaultAzureCredentialOptions
            {
                // Exclude credentials that won't work in Docker
                ExcludeEnvironmentCredential = false,  // Keep enabled for Service Principal support
                ExcludeManagedIdentityCredential = false,  // Keep enabled for Azure deployments
                ExcludeAzureCliCredential = false,  // Keep enabled - this is what we want for Docker
                ExcludeVisualStudioCredential = true,  // Disable - not available in Docker
                ExcludeVisualStudioCodeCredential = true,  // Disable - not available in Docker
                ExcludeAzurePowerShellCredential = true,  // Disable - not available in Docker
                ExcludeInteractiveBrowserCredential = true,  // Disable - not available in Docker
                ExcludeSharedTokenCacheCredential = true,  // Disable - not available in Docker
            });

            // Add configuration with automatic reload
            builder.AddAzureKeyVault(
                new Uri(keyVaultUri),
                credential,
                new AzureKeyVaultConfigurationOptions
                {
                    // Automatically reload secrets (default: 12 hours)
                    ReloadInterval = reloadInterval ?? TimeSpan.FromHours(12)
                });

            Console.WriteLine($"Azure Key Vault configured: {keyVaultUri}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"WARNING: Failed to configure Azure Key Vault: {ex.Message}");
            Console.WriteLine($"Full error: {ex}");
            Console.WriteLine("Key Vault authentication failed. The application will continue without Key Vault secrets.");
            Console.WriteLine("To use Key Vault, ensure one of the following:");
            Console.WriteLine("  1. Set AZURE_TENANT_ID, AZURE_CLIENT_ID, and AZURE_CLIENT_SECRET environment variables");
            Console.WriteLine("  2. Use Azure Managed Identity (when running on Azure)");
            Console.WriteLine("  3. Mount Azure CLI token cache: -v ${USERPROFILE}/.azure:/root/.azure:rw");
            Console.WriteLine("  4. Set KeyVault:Enabled=false to disable Key Vault");
            // Don't throw - allow application to start without Key Vault
        }

        return builder;
    }
}

