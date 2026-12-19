using './document-microservice.bicep'

param environment = 'prod'
param location = 'eastus'
param owner = 'Bill Ziss'
param appServicePlanSku = 'S1'

// Service-specific Key Vault: set to true if this service needs its own Key Vault
param createServiceKeyVault = false
param keyVaultSku = 'standard' // Use 'premium' if you need HSM-backed keys

// Prod: same as dev/staging for now (open access)
param publicAccessEnabled = true
param apimIpAddresses = []

