// Reusable App Service module
// Creates an App Service with standard configuration, Application Insights integration, and Key Vault references

@description('Name of the App Service')
param appServiceName string

@description('Location for the resource')
param location string

@description('App Service Plan resource ID')
param appServicePlanId string

@description('Environment name for tagging and configuration')
param environment string

@description('Owner tag value')
param owner string

@description('Subscription ID for Application Insights reference')
param subscriptionId string

@description('Resource group name for Application Insights reference')
param resourceGroupName string

@description('Application Insights name')
param appInsightsName string

@description('App Service Plan SKU (for alwaysOn configuration)')
param appServicePlanSku string

@description('Enable public network access')
param publicAccessEnabled bool

@description('Service-specific Key Vault URI (optional - empty string if not used)')
param keyVaultUri string = ''

@description('Shared Key Vault URI (required - references datum-keyvault-{env})')
param sharedKeyVaultUri string

// Tags
var tags = {
  ENV: environment
  environment: environment
  owner: owner
  ManagedBy: owner
  'hidden-link: /app-insights-resource-id': '/subscriptions/${subscriptionId}/resourceGroups/${resourceGroupName}/providers/microsoft.insights/components/${appInsightsName}'
}

// Reference existing Application Insights
resource appInsights 'Microsoft.Insights/components@2020-02-02' existing = {
  name: appInsightsName
}

// App Service
resource appService 'Microsoft.Web/sites@2024-04-01' = {
  name: appServiceName
  location: location
  tags: tags
  kind: 'app,linux'
  identity: {
    type: 'SystemAssigned'
  }
  properties: {
    enabled: true
    serverFarmId: appServicePlanId
    reserved: true
    httpsOnly: true
    publicNetworkAccess: publicAccessEnabled ? 'Enabled' : 'Disabled'
    clientAffinityEnabled: false
    keyVaultReferenceIdentity: 'SystemAssigned'
    siteConfig: {
      linuxFxVersion: 'DOTNETCORE|8.0'
      alwaysOn: appServicePlanSku != 'F1'
      http20Enabled: true
      minTlsVersion: '1.3'
      ftpsState: 'Disabled'
      appSettings: concat([
        {
          name: 'APPLICATIONINSIGHTS_CONNECTION_STRING'
          value: appInsights.properties.ConnectionString
        }
        {
          name: 'ApplicationInsightsAgent_EXTENSION_VERSION'
          value: '~3'
        }
        {
          name: 'XDT_MicrosoftApplicationInsights_Mode'
          value: 'Recommended'
        }
        {
          name: 'ASPNETCORE_ENVIRONMENT'
          value: environment == 'prod' ? 'Production' : (environment == 'staging' ? 'Staging' : 'Development')
        }
        {
          name: 'SharedKeyVault__VaultUri'
          value: sharedKeyVaultUri
        }
        // App uses KeyVault:Uri for DefaultAzureCredential; use shared vault so Managed Identity can read secrets
        {
          name: 'KeyVault__Uri'
          value: sharedKeyVaultUri
        }
      ], keyVaultUri != '' ? [
        {
          name: 'KeyVault__VaultUri'
          value: keyVaultUri
        }
      ] : [])
    }
  }
}

// Disable FTP publishing credentials
resource ftpPolicy 'Microsoft.Web/sites/basicPublishingCredentialsPolicies@2024-04-01' = {
  parent: appService
  name: 'ftp'
  properties: {
    allow: false
  }
}

// Disable SCM publishing credentials (use managed identity/Azure DevOps instead)
resource scmPolicy 'Microsoft.Web/sites/basicPublishingCredentialsPolicies@2024-04-01' = {
  parent: appService
  name: 'scm'
  properties: {
    allow: false
  }
}

// Outputs
output id string = appService.id
output name string = appService.name
output principalId string = appService.identity.principalId
output defaultHostName string = appService.properties.defaultHostName

