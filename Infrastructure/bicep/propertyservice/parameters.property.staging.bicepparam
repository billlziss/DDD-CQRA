using './property-microservice.bicep'

param environment = 'staging'
param location = 'eastus'
param owner = 'Bill Ziss'
param appServicePlanSku = 'B1'

// Service-specific Key Vault: set to true if this service needs its own Key Vault
param createServiceKeyVault = false
param keyVaultSku = 'standard'

// Staging: open during development, lock down before release
// To lock down: set publicAccessEnabled = false and add APIM IPs
param publicAccessEnabled = true
param apimIpAddresses = [
  // Uncomment and add APIM IPs when locking down before release:
  // '20.xx.xx.xx'
]

