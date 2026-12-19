// Reusable App Service Web Config module
// Configures web settings, IP restrictions, and security settings

@description('App Service name')
param appServiceName string

@description('Environment name for configuration')
param environment string

@description('App Service Plan SKU (for alwaysOn configuration)')
param appServicePlanSku string

@description('Enable public network access')
param publicAccessEnabled bool

@description('APIM public IP address(es) - required when publicAccessEnabled is false')
param apimIpAddresses array = []

// IP restriction rules - allow APIM only when locked down
var apimIpRules = [for (ip, i) in apimIpAddresses: {
  ipAddress: '${ip}/32'
  action: 'Allow'
  priority: 100 + i
  name: 'APIM-${i}'
  description: 'Allow APIM'
}]

var denyAllRule = [
  {
    ipAddress: 'Any'
    action: 'Deny'
    priority: 2147483647
    name: 'Deny all'
    description: 'Deny all other traffic'
  }
]

var openAccessRule = [
  {
    ipAddress: 'Any'
    action: 'Allow'
    priority: 2147483647
    name: 'Allow all'
    description: 'Allow all access'
  }
]

// Determine which rules to apply
var ipSecurityRules = publicAccessEnabled ? openAccessRule : concat(apimIpRules, denyAllRule)

// Reference App Service
resource appService 'Microsoft.Web/sites@2024-04-01' existing = {
  name: appServiceName
}

// Web config
resource webConfig 'Microsoft.Web/sites/config@2024-04-01' = {
  parent: appService
  name: 'web'
  properties: {
    linuxFxVersion: 'DOTNETCORE|8.0'
    alwaysOn: appServicePlanSku != 'F1'
    http20Enabled: true
    minTlsVersion: '1.3'
    scmMinTlsVersion: '1.3'
    ftpsState: 'Disabled'
    publicNetworkAccess: publicAccessEnabled ? 'Enabled' : 'Disabled'
    loadBalancing: 'LeastRequests'
    managedPipelineMode: 'Integrated'
    use32BitWorkerProcess: false
    webSocketsEnabled: false
    requestTracingEnabled: false
    remoteDebuggingEnabled: false
    httpLoggingEnabled: true
    detailedErrorLoggingEnabled: environment != 'prod'
    ipSecurityRestrictions: ipSecurityRules
    scmIpSecurityRestrictions: ipSecurityRules
    scmIpSecurityRestrictionsUseMain: false
  }
}

