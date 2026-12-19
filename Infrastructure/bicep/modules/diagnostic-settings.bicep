// Reusable Diagnostic Settings module
// Configures diagnostic settings to send logs and metrics to Log Analytics Workspace
// Note: This module is scoped to App Services. For other resource types, create specific modules.

@description('App Service name')
param appServiceName string

@description('Name for the diagnostic setting')
param diagnosticSettingName string

@description('Log Analytics Workspace resource ID')
param logAnalyticsWorkspaceId string

// Reference App Service
resource appService 'Microsoft.Web/sites@2024-04-01' existing = {
  name: appServiceName
}

// Diagnostic settings - send logs to Log Analytics
resource diagnosticSettings 'Microsoft.Insights/diagnosticSettings@2021-05-01-preview' = {
  name: diagnosticSettingName
  scope: appService
  properties: {
    workspaceId: logAnalyticsWorkspaceId
    logs: [
      {
        category: 'AppServiceHTTPLogs'
        enabled: true
      }
      {
        category: 'AppServiceConsoleLogs'
        enabled: true
      }
      {
        category: 'AppServiceAppLogs'
        enabled: true
      }
      {
        category: 'AppServicePlatformLogs'
        enabled: true
      }
    ]
    metrics: [
      {
        category: 'AllMetrics'
        enabled: true
      }
    ]
  }
}

