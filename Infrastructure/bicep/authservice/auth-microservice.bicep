// Auth Microservice - App Service Plan + App Service
// Uses modular Bicep components for reusability
// Deploy: az deployment group create -g rg-micsvc-{env} -f bicep/auth-microservice.bicep -p bicep/parameters.auth.{env}.bicepparam

@description('Environment name (dev, staging, prod)')
@allowed(['dev', 'staging', 'prod'])
param environment string

@description('Location for all resources')
param location string = 'eastus'

@description('Owner tag value')
param owner string = 'Bill Ziss'

@description('App Service Plan SKU')
param appServicePlanSku string = 'B1'

@description('Subscription ID for Application Insights reference')
param subscriptionId string = subscription().subscriptionId

@description('Enable public network access (all environments open for now)')
param publicAccessEnabled bool = true  // All environments open by default

@description('APIM public IP address(es) - required when publicAccessEnabled is false')
param apimIpAddresses array = []

@description('Create a service-specific Key Vault (optional - some services may not need one)')
param createServiceKeyVault bool = false

@description('Key Vault SKU (only used if createServiceKeyVault is true)')
@allowed(['standard', 'premium'])
param keyVaultSku string = 'standard'

// Resource names
// AuthService uses 'auth' in resource names (appsvc-micsvc-auth-{env})
var serviceName = 'auth'
var appServicePlanName = 'asp-micsvc-${serviceName}-${environment}'
var appServiceName = 'appsvc-micsvc-${serviceName}-${environment}'
var keyVaultName = 'kv-micsvc-${serviceName}-${environment}'
// Use existing shared Key Vaults: datum-keyvault-dev, datum-keyvault-staging, datum-keyvault-prod
var sharedKeyVaultName = 'datum-keyvault-${environment}'
var appInsightsName = 'appi-micsvc-${environment}'
var logAnalyticsWorkspaceName = 'law-micsvc-${environment}'
var resourceGroupName = 'rg-micsvc-${environment}'

// Reference existing shared resources
resource appInsights 'Microsoft.Insights/components@2020-02-02' existing = {
  name: appInsightsName
}

resource logAnalyticsWorkspace 'Microsoft.OperationalInsights/workspaces@2022-10-01' existing = {
  name: logAnalyticsWorkspaceName
}

resource sharedKeyVault 'Microsoft.KeyVault/vaults@2023-07-01' existing = {
  name: sharedKeyVaultName
}

// Module: App Service Plan
module appServicePlanModule 'modules/app-service-plan.bicep' = {
  name: 'app-service-plan-${serviceName}'
  params: {
    appServicePlanName: appServicePlanName
    location: location
    appServicePlanSku: appServicePlanSku
    environment: environment
    owner: owner
  }
}

// Module: Service-Specific Key Vault (optional)
module keyVaultModule 'modules/key-vault.bicep' = if (createServiceKeyVault) {
  name: 'key-vault-${serviceName}'
  params: {
    keyVaultName: keyVaultName
    location: location
    environment: environment
    owner: owner
    keyVaultSku: keyVaultSku
    publicAccessEnabled: publicAccessEnabled
    apimIpAddresses: apimIpAddresses
  }
}

// Module: App Service
module appServiceModule 'modules/app-service.bicep' = {
  name: 'app-service-${serviceName}'
  params: {
    appServiceName: appServiceName
    location: location
    appServicePlanId: appServicePlanModule.outputs.id
    environment: environment
    owner: owner
    subscriptionId: subscriptionId
    resourceGroupName: resourceGroupName
    appInsightsName: appInsightsName
    appServicePlanSku: appServicePlanSku
    publicAccessEnabled: publicAccessEnabled
    keyVaultUri: createServiceKeyVault ? 'https://${keyVaultName}${az.environment().suffixes.keyvaultDns}/' : ''
    sharedKeyVaultUri: 'https://${sharedKeyVaultName}${az.environment().suffixes.keyvaultDns}/'
  }
}

// Module: App Service Web Config
module webConfigModule 'modules/app-service-web-config.bicep' = {
  name: 'web-config-${serviceName}'
  params: {
    appServiceName: appServiceName
    environment: environment
    appServicePlanSku: appServicePlanSku
    publicAccessEnabled: publicAccessEnabled
    apimIpAddresses: apimIpAddresses
  }
}

// Module: Key Vault RBAC - Service-Specific Key Vault (only if Key Vault is created)
module keyVaultRbacModule 'modules/key-vault-rbac.bicep' = if (createServiceKeyVault) {
  name: 'key-vault-rbac-${serviceName}'
  params: {
    keyVaultName: keyVaultName
    principalId: appServiceModule.outputs.principalId
    principalType: 'ServicePrincipal'
  }
}

// Module: Key Vault RBAC - Shared Key Vault
module sharedKeyVaultRbacModule 'modules/key-vault-rbac.bicep' = {
  name: 'shared-key-vault-rbac-${serviceName}'
  params: {
    keyVaultName: sharedKeyVaultName
    principalId: appServiceModule.outputs.principalId
    principalType: 'ServicePrincipal'
  }
}

// Module: Diagnostic Settings
module diagnosticSettingsModule 'modules/diagnostic-settings.bicep' = {
  name: 'diagnostic-settings-${serviceName}'
  params: {
    appServiceName: appServiceName
    diagnosticSettingName: 'diag-${appServiceName}'
    logAnalyticsWorkspaceId: logAnalyticsWorkspace.id
  }
}

// Outputs
output appServicePlanId string = appServicePlanModule.outputs.id
output appServicePlanName string = appServicePlanModule.outputs.name
output appServiceId string = appServiceModule.outputs.id
output appServiceName string = appServiceModule.outputs.name
output appServicePrincipalId string = appServiceModule.outputs.principalId
output defaultHostName string = appServiceModule.outputs.defaultHostName
output keyVaultId string = createServiceKeyVault ? keyVaultModule.outputs.id : ''
output keyVaultName string = createServiceKeyVault ? keyVaultModule.outputs.name : ''
output keyVaultUri string = createServiceKeyVault ? keyVaultModule.outputs.vaultUri : ''
output sharedKeyVaultId string = sharedKeyVault.id
output sharedKeyVaultName string = sharedKeyVault.name
output sharedKeyVaultUri string = sharedKeyVault.properties.vaultUri
output appInsightsName string = appInsights.name
output appInsightsConnectionString string = appInsights.properties.ConnectionString
output logAnalyticsWorkspaceName string = logAnalyticsWorkspace.name

