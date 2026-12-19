// Shared Infrastructure - Log Analytics Workspace + Application Insights
// Deploy this FIRST before deploying individual microservices
// Deploy: az deployment group create -g rg-micsvc-{env} -f shared-infrastructure.bicep -p environment={env}

@description('Environment name (dev, staging, prod)')
@allowed(['dev', 'staging', 'prod'])
param environment string

@description('Location for all resources')
param location string = 'eastus'

@description('Owner tag value')
param owner string = 'Bill Ziss'

@description('Log Analytics Workspace SKU')
@allowed(['PerGB2018', 'Free', 'Standalone', 'PerNode'])
param lawSku string = 'PerGB2018'

@description('Log Analytics data retention in days')
@minValue(30)
@maxValue(730)
param lawRetentionInDays int = environment == 'prod' ? 90 : 30

// Resource names
var logAnalyticsWorkspaceName = 'law-micsvc-${environment}'
var appInsightsName = 'appi-micsvc-${environment}'
// Use existing Key Vaults: datum-keyvault-dev, datum-keyvault-staging, datum-keyvault-prod
var sharedKeyVaultName = 'datum-keyvault-${environment}'

// Tags
var tags = {
  ENV: environment
  environment: environment
  owner: owner
  ManagedBy: owner
}

// Reference existing Log Analytics Workspace (or create if doesn't exist)
resource logAnalyticsWorkspace 'Microsoft.OperationalInsights/workspaces@2022-10-01' = {
  name: logAnalyticsWorkspaceName
  location: location
  tags: tags
  properties: {
    sku: {
      name: lawSku
    }
    retentionInDays: lawRetentionInDays
    features: {
      enableLogAccessUsingOnlyResourcePermissions: true
    }
    workspaceCapping: {
      dailyQuotaGb: environment == 'prod' ? -1 : 1 // -1 = unlimited, 1GB cap for dev/staging
    }
    publicNetworkAccessForIngestion: 'Enabled'
    publicNetworkAccessForQuery: 'Enabled'
  }
}

// Application Insights
resource appInsights 'Microsoft.Insights/components@2020-02-02' = {
  name: appInsightsName
  location: location
  tags: tags
  kind: 'web'
  properties: {
    Application_Type: 'web'
    Flow_Type: 'Bluefield'
    Request_Source: 'rest'
    WorkspaceResourceId: logAnalyticsWorkspace.id
    IngestionMode: 'LogAnalytics'
    publicNetworkAccessForIngestion: 'Enabled'
    publicNetworkAccessForQuery: 'Enabled'
    RetentionInDays: lawRetentionInDays
    DisableLocalAuth: false
    ForceCustomerStorageForProfiler: false
  }
}

// Reference existing shared Key Vault (datum-keyvault-{env})
// These Key Vaults already exist and are managed separately
resource sharedKeyVault 'Microsoft.KeyVault/vaults@2023-07-01' existing = {
  name: sharedKeyVaultName
}

// Outputs
output logAnalyticsWorkspaceId string = logAnalyticsWorkspace.id
output logAnalyticsWorkspaceName string = logAnalyticsWorkspace.name
output appInsightsId string = appInsights.id
output appInsightsName string = appInsights.name
output appInsightsConnectionString string = appInsights.properties.ConnectionString
output appInsightsInstrumentationKey string = appInsights.properties.InstrumentationKey
output sharedKeyVaultId string = sharedKeyVault.id
output sharedKeyVaultName string = sharedKeyVault.name
output sharedKeyVaultUri string = sharedKeyVault.properties.vaultUri