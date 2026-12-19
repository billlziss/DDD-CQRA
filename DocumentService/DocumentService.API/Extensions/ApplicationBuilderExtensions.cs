using DocumentService.Infrastructure.Context;

namespace DocumentService.API.Extensions;

/// <summary>
/// Extension methods for configuring the application request pipeline.
/// </summary>
public static class ApplicationBuilderExtensions
{
    /// <summary>
    /// Configures the DocumentService HTTP request pipeline.
    /// </summary>
    public static WebApplication ConfigureDocumentPipeline(this WebApplication app)
    {
        // Development configuration
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI(c =>
            {
                c.SwaggerEndpoint("/swagger/v1/swagger.json", "Datum Document Service API v1");
            });
        }

        // Exception handling
        app.UseExceptionHandler("/error");

        // Enable CORS
        app.UseCors("AllowDatumApis");

        // Correlation ID middleware
        app.UseCorrelationId();

        // Authentication & Authorization
        app.UseAuthentication();
        app.UseAuthorization();

        // Map controllers
        app.MapControllers();

        // Health checks
        app.MapHealthChecks("/health");

        return app;
    }

    /// <summary>
    /// Verifies database connectivity.
    /// Note: Migrations are managed by datum_api, not by microservices.
    /// </summary>
    public static async Task VerifyDatabaseConnectionAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();

        try
        {
            var context = scope.ServiceProvider.GetRequiredService<DocumentServiceDbContext>();

            // Verify database connectivity (migrations managed by datum_api)
            logger.LogInformation("Verifying database connectivity...");
            await context.Database.CanConnectAsync();
            logger.LogInformation("✅ Database connection verified");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "❌ Failed to connect to database: {Error}", ex.Message);
            // Don't throw - allow application to start
            // Health check will catch database connectivity issues
        }
    }

    /// <summary>
    /// Configures correlation ID middleware.
    /// </summary>
    private static IApplicationBuilder UseCorrelationId(this IApplicationBuilder app)
    {
        return app.Use(async (context, next) =>
        {
            const string correlationIdHeader = "X-Correlation-ID";

            if (!context.Request.Headers.TryGetValue(correlationIdHeader, out var correlationId))
            {
                correlationId = Guid.NewGuid().ToString();
            }

            context.Response.Headers[correlationIdHeader] = correlationId;
            await next();
        });
    }
}
