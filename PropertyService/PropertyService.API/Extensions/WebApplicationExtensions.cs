using PropertyService.API.Middleware;
using PropertyService.Infrastructure.Context;
using PropertyService.Infrastructure.Seeding;
using Datum.Shared.Api.CorrelationId;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace PropertyService.API.Extensions;

/// <summary>
/// Extension methods for configuring the WebApplication pipeline.
/// </summary>
public static class WebApplicationExtensions
{
    /// <summary>
    /// Verifies database connectivity and optionally seeds data.
    /// Note: Migrations are managed by datum_api, not by microservices.
    /// </summary>
    public static async Task VerifyDatabaseConnectionAsync(this WebApplication app)
    {
        using (var scope = app.Services.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<PropertyServiceDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            
            try
            {
                // Verify database connectivity (migrations managed by datum_api)
                await context.Database.CanConnectAsync();
                logger.LogInformation("✅ Database connection verified ({Environment})", app.Environment.EnvironmentName);
                
                // Seed data if in Development/Local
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
    }

    /// <summary>
    /// Configures the HTTP request pipeline for PropertyService.
    /// </summary>
    public static WebApplication ConfigurePropertyPipeline(this WebApplication app)
    {
        // Correlation ID middleware should be early in pipeline (before exception handling, logging, etc.)
        app.UseCorrelationId();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        // app.UseHttpsRedirection();
        app.UseCors("AllowDatumApis");
        app.UseValidationExceptionHandler();
        app.UseAuthentication();
        app.UseAuthorization();

        // Map health check endpoint
        app.MapHealthChecks("/health");
        app.MapControllers();

        return app;
    }
}

