using PropertyService.API.Extensions;
using Datum.Shared.Api.CorrelationId;
using Datum.Shared.KeyVault;

var builder = WebApplication.CreateBuilder(args);

// ============================================================================
// AZURE KEY VAULT CONFIGURATION
// ============================================================================
// Configure Azure Key Vault for all environments (shared extension method)
// Local (Development) and Dev environments share datum-keyvault-staging
// Staging uses datum-keyvault-staging
// Production uses datum-keyvault-prod
//
// Key Vault secrets are mapped to configuration:
// - "ConnectionStrings--DefaultConnection" -> "ConnectionStrings:DefaultConnection"
// - "Authentication--JwtKey" -> "Authentication:JwtKey"
// Azure Key Vault automatically maps double dashes (--) to colons (:) in config paths
builder.Configuration.AddDatumKeyVault();

// Add all API layer services
builder.Services.AddPropertyApiLayer(builder.Configuration);

var app = builder.Build();

// Verify database connectivity (migrations managed by datum_api)
await app.VerifyDatabaseConnectionAsync();

// Configure HTTP request pipeline
app.ConfigurePropertyPipeline();

app.Run();
