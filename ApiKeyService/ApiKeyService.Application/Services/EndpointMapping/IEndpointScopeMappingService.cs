namespace ApiKeyService.Application.Services;

/// <summary>
/// Service for retrieving required scopes for API endpoints.
/// Used by the authorization handler to enforce scope-based access control.
/// </summary>
public interface IEndpointScopeMappingService
{
    /// <summary>
    /// Get required scopes for an endpoint based on HTTP method and path.
    /// Returns list of scopes where ANY one is sufficient (OR logic).
    /// Returns empty list if no mapping found (allows access).
    /// </summary>
    Task<List<string>> GetRequiredScopesAsync(string httpMethod, string path, CancellationToken ct = default);
}

