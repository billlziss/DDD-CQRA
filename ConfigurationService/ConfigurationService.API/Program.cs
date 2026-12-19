using ConfigurationService.API.Extensions;
using Datum.Shared.KeyVault;

var builder = WebApplication.CreateBuilder(args);

// ============================================================================
// AZURE KEY VAULT CONFIGURATION
// ============================================================================
// Configure Azure Key Vault if enabled
// Key Vault secrets are mapped to configuration:
// - "ConnectionStrings--DefaultConnection" -> "ConnectionStrings:DefaultConnection"
builder.Configuration.AddDatumKeyVault();

// Add all API layer services
builder.Services.AddConfigurationApiLayer(builder.Configuration);

var app = builder.Build();

// Verify database connectivity (migrations managed by datum_api)
await app.VerifyDatabaseConnectionAsync();

// Configure HTTP request pipeline
app.ConfigureConfigurationPipeline();

app.Run();
