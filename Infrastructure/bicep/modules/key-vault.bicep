// Reusable Key Vault module
// Creates a Key Vault with RBAC authorization and network access controls

@description('Name of the Key Vault')
param keyVaultName string

@description('Location for the resource')
param location string

@description('Environment name for tagging and configuration')
param environment string

@description('Owner tag value')
param owner string

@description('Key Vault SKU')
@allowed(['standard', 'premium'])
param keyVaultSku string = 'standard'

@description('Enable public network access')
param publicAccessEnabled bool

@description('APIM public IP address(es) - required when publicAccessEnabled is false')
param apimIpAddresses array = []

// Tags
var tags = {
  ENV: environment
  environment: environment
  owner: owner
  ManagedBy: owner
}

// Key Vault
resource keyVault 'Microsoft.KeyVault/vaults@2023-07-01' = {
  name: keyVaultName
  location: location
  tags: tags
  properties: {
    sku: {
      family: 'A'
      name: keyVaultSku
    }
    tenantId: subscription().tenantId
    enabledForDeployment: false
    enabledForDiskEncryption: false
    enabledForTemplateDeployment: false
    enableSoftDelete: true
    softDeleteRetentionInDays: environment == 'prod' ? 90 : 7
    enablePurgeProtection: environment == 'prod' ? true : null // Can't disable once enabled
    enableRbacAuthorization: true // Use RBAC instead of access policies
    publicNetworkAccess: publicAccessEnabled ? 'Enabled' : 'Disabled'
    networkAcls: {
      defaultAction: publicAccessEnabled ? 'Allow' : 'Deny'
      bypass: 'AzureServices'
      ipRules: publicAccessEnabled ? [] : [for (ip, i) in apimIpAddresses: {
        value: '${ip}/32'
        action: 'Allow'
      }]
      virtualNetworkRules: []
    }
  }
}

// Outputs
output id string = keyVault.id
output name string = keyVault.name
output vaultUri string = keyVault.properties.vaultUri

