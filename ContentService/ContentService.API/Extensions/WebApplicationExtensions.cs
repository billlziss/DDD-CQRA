using ContentService.API.Middleware;
using ContentService.Infrastructure.Context;
using Datum.Shared.Api.CorrelationId;
using Datum.Shared.Api.TenantResolution;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ContentService.API.Extensions;

/// <summary>
/// Extension methods for configuring the WebApplication pipeline.
/// </summary>
public static class WebApplicationExtensions
{
    /// <summary>
    /// Verifies database connectivity.
    /// Note: Migrations are managed by datum_api, not by microservices.
    /// </summary>
    public static async Task VerifyDatabaseConnectionAsync(this WebApplication app)
    {
        using (var scope = app.Services.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<ContentServiceDbContext>();
            var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
            
            try
            {
                // Verify database connectivity (migrations managed by datum_api)
                await context.Database.CanConnectAsync();
                logger.LogInformation("✅ Database connection verified ({Environment})", app.Environment.EnvironmentName);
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
    /// Configures the HTTP request pipeline for ContentService.
    /// </summary>
    public static WebApplication ConfigureContentPipeline(this WebApplication app)
    {
        // Correlation ID middleware should be early in pipeline (before exception handling, logging, etc.)
        app.UseCorrelationId();

        // Tenant resolution middleware (resolves ConfigurationId from X-Site-URL and X-Activation-Key headers)
        // Should be after correlation ID but before authentication
        app.UseTenantResolution();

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
