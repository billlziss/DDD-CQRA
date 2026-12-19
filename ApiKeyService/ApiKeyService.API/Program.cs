using ApiKeyService.API.Extensions;
using ApiKeyService.Infrastructure.Context;
using ApiKeyService.Infrastructure.Seeding;
using ApiKeyService.Infrastructure.Services;
using Datum.Shared.KeyVault;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

var builder = WebApplication.CreateBuilder(args);

// ============================================================================
// AZURE KEY VAULT CONFIGURATION
// ============================================================================
// Configure Azure Key Vault for all environments (shared extension method)
// Base config and Development use datum-keyvault-dev; overridden per env by appsettings.{Environment}.json or App Service settings
// Staging uses datum-keyvault-staging; Production uses datum-keyvault-prod
builder.Configuration.AddDatumKeyVault();

// Add all API layer services
builder.Services.AddApiLayer(builder.Configuration);

var app = builder.Build();

// ============================================================================
// DATABASE CONNECTION VERIFICATION & SEEDING
// ============================================================================
// Note: Migrations are managed by datum_api, not by microservices.
// Only verify connectivity and optionally seed data.
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ApiKeyServiceDbContext>();
    var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
    
    try
    {
        // Verify database connectivity (migrations managed by datum_api)
        await context.Database.CanConnectAsync();
        logger.LogInformation("✅ Database connection verified ({Environment})", app.Environment.EnvironmentName);
        
        // Seed initial data (only in Development/Local)
        if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Local"))
        {
            var seeder = scope.ServiceProvider.GetRequiredService<IDatabaseSeeder>();
            await seeder.SeedAsync();
            logger.LogInformation("✅ Database seeded successfully");
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "❌ Failed to connect to database: {Error}", ex.Message);
        // Don't throw - allow application to start
        // Health check will catch database connectivity issues
    }
}

// Configure HTTP request pipeline
app.UseApiPipeline();

await app.RunAsync();

