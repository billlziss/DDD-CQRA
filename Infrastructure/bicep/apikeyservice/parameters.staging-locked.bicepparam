using './apikey-microservice.bicep' // or jwt-microservice.bicep

param environment = 'staging'
param location = 'eastus'
param owner = 'Bill Ziss'
param appServicePlanSku = 'B1'
param keyVaultSku = 'standard'

// Staging locked down: use this parameter file before release
param publicAccessEnabled = false
param apimIpAddresses = [
  // Required - get from: az apim show -n apim-datum-staging -g rg-micsvc-staging --query "publicIpAddresses"
  // '20.xx.xx.xx'
]