using './property-microservice.bicep'

param environment = 'dev'
param location = 'eastus'
param owner = 'Bill Ziss'
param appServicePlanSku = 'B1'

// Service-specific Key Vault: set to true if this service needs its own Key Vault
param createServiceKeyVault = false
param keyVaultSku = 'standard'

// Dev: always open for developer access
param publicAccessEnabled = true
param apimIpAddresses = []

