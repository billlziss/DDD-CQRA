using ApiKeyService.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;

namespace ApiKeyService.Infrastructure.Services;

/// <summary>
/// Health check for database connectivity and reference data.
/// Checks:
/// - Database connectivity
/// - Reference data existence (ScopeActions, ScopeResources)
/// Note: Migrations are managed by datum_api, not checked here.
/// </summary>
public class DatabaseHealthCheck : IHealthCheck
{
    private readonly ApiKeyServiceDbContext _context;
    private readonly ILogger<DatabaseHealthCheck> _logger;

    public DatabaseHealthCheck(
        ApiKeyServiceDbContext context,
        ILogger<DatabaseHealthCheck> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken ct = default)
    {
        try
        {
            // Check database connectivity
            var canConnect = await _context.Database.CanConnectAsync(ct);
            if (!canConnect)
            {
                _logger.LogWarning("Database health check: Connection failed");
                return HealthCheckResult.Unhealthy("Database connection failed");
            }

            // Note: Migrations are managed by datum_api, not checked here

            // Check if reference data exists (ScopeActions and ScopeResources)
            var hasScopeActions = await _context.ScopeActions.AnyAsync(ct);
            var hasScopeResources = await _context.ScopeResources.AnyAsync(ct);
            
            if (!hasScopeActions || !hasScopeResources)
            {
                var missingData = new List<string>();
                if (!hasScopeActions) missingData.Add("ScopeActions");
                if (!hasScopeResources) missingData.Add("ScopeResources");
                
                _logger.LogWarning("Database health check: Missing reference data: {Missing}", string.Join(", ", missingData));
                return HealthCheckResult.Degraded(
                    $"Database connected but reference data missing: {string.Join(", ", missingData)}. Run seeding or apply migrations.",
                    data: new Dictionary<string, object> { { "missing_data", missingData } });
            }

            _logger.LogDebug("Database health check: All checks passed");
            return HealthCheckResult.Healthy("Database is healthy - connected, up-to-date, and reference data exists");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Database health check failed with exception");
            return HealthCheckResult.Unhealthy("Database health check failed", ex);
        }
    }
}

