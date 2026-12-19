// Reusable App Service Plan module
// Creates a Linux App Service Plan with standard configuration

@description('Name of the App Service Plan')
param appServicePlanName string

@description('Location for the resource')
param location string

@description('App Service Plan SKU (e.g., B1, S1, P1)')
param appServicePlanSku string

@description('Environment name for tagging')
param environment string

@description('Owner tag value')
param owner string

// Tags
var tags = {
  ENV: environment
  environment: environment
  owner: owner
}

// App Service Plan
resource appServicePlan 'Microsoft.Web/serverfarms@2024-04-01' = {
  name: appServicePlanName
  location: location
  tags: tags
  kind: 'linux'
  sku: {
    name: appServicePlanSku
    tier: appServicePlanSku == 'B1' ? 'Basic' : (appServicePlanSku == 'S1' ? 'Standard' : 'Premium')
  }
  properties: {
    reserved: true // Required for Linux
  }
}

// Outputs
output id string = appServicePlan.id
output name string = appServicePlan.name

