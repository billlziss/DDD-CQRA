using Datum.Shared.KeyVault;
using DocumentService.API.Extensions;

var builder = WebApplication.CreateBuilder(args);

// ============================================================================
// AZURE KEY VAULT CONFIGURATION
// ============================================================================
// Configure Azure Key Vault if enabled
builder.Configuration.AddDatumKeyVault();

// Add all API layer services
builder.Services.AddDocumentApiLayer(builder.Configuration);

var app = builder.Build();

// Verify database connectivity (migrations managed by datum_api)
await app.VerifyDatabaseConnectionAsync();

// Configure HTTP request pipeline
app.ConfigureDocumentPipeline();

app.Run();
