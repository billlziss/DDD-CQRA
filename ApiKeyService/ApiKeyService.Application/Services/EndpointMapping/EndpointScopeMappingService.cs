using ApiKeyService.Domain.Entities;
using ApiKeyService.Domain.Interfaces;
using Microsoft.Extensions.Logging;

namespace ApiKeyService.Application.Services;

/// <summary>
/// Service for retrieving required scopes for API endpoints.
/// Caching is handled by Infrastructure layer (CachedEndpointScopeMappingRepository).
///
/// IMPORTANT: This service returns empty list when no mapping is found or on error.
/// The DynamicScopeAuthorizationHandler treats empty list as DENY (fail-closed).
/// This is the correct security posture - all API key endpoints must have explicit mappings.
/// </summary>
public class EndpointScopeMappingService : IEndpointScopeMappingService
{
    private readonly IEndpointScopeMappingRepository _repository;
    private readonly ILogger<EndpointScopeMappingService> _logger;

    public EndpointScopeMappingService(
        IEndpointScopeMappingRepository repository,
        ILogger<EndpointScopeMappingService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public async Task<List<string>> GetRequiredScopesAsync(string httpMethod, string path, CancellationToken ct = default)
    {
        try
        {
            // Get active mappings (caching handled by Infrastructure layer)
            var mappings = await _repository.GetActiveAsync(ct);

            // Filter by HTTP method (case-insensitive using value object)
            var methodMappings = mappings
                .Where(m => m.HttpMethod.Value.Equals(httpMethod, StringComparison.OrdinalIgnoreCase))
                .ToList();

            // Find first matching route using the Route value object's Matches method
            EndpointScopeMapping? matchingMapping = null;
            foreach (var candidate in methodMappings)
            {
                if (candidate.Route.Matches(path))
                {
                    matchingMapping = candidate;
                    break; // Early exit - stop searching after first match
                }
            }

            if (matchingMapping == null)
            {
                if (_logger.IsEnabled(LogLevel.Debug))
                {
                    _logger.LogDebug("No scope mapping found for {Method} {Path}", httpMethod, path);
                }
                // No mapping found - return empty list
                // NOTE: Authorization handler enforces fail-closed (denies when empty)
                return new List<string>();
            }

            // Get required scopes (convert from Scope value objects to strings)
            var scopes = matchingMapping.RequiredScopes.Select(s => s.Value).ToList();

            if (!scopes.Any())
            {
                _logger.LogWarning("Empty RequiredScopes for mapping {MappingId}", matchingMapping.Id.Value);
                // Empty scopes in mapping - return empty list
                // NOTE: Authorization handler enforces fail-closed (denies when empty)
                return new List<string>();
            }

            if (_logger.IsEnabled(LogLevel.Debug))
            {
                _logger.LogDebug("Found scope requirement for {Method} {Path}: {@Scopes}",
                    httpMethod, path, scopes);
            }

            return scopes;
        }
        catch (Exception ex)
        {
            // Log error and return empty list
            // NOTE: Authorization handler enforces fail-closed - this results in DENY
            // This is secure: on error, access is denied rather than granted
            _logger.LogError(ex, "Error getting required scopes for {Method} {Path}. Returning empty list (authorization will deny).", httpMethod, path);
            return new List<string>();
        }
    }
}

