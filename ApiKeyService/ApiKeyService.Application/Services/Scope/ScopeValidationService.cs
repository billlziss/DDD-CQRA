using ApiKeyService.Domain.Interfaces;
using ApiKeyService.Domain.ValueObjects;

namespace ApiKeyService.Application.Services;

/// <summary>
/// Application service for scope validation.
/// This service depends on repositories, so it's appropriately in the Application layer.
/// </summary>
public class ScopeValidationService : IScopeValidationService
{
    private readonly IScopeDefinitionRepository _scopeRepository;

    public ScopeValidationService(IScopeDefinitionRepository scopeRepository)
    {
        _scopeRepository = scopeRepository;
    }

    public async Task<List<string>> ValidateScopesAsync(List<string> scopes, CancellationToken ct = default)
    {
        if (scopes == null || !scopes.Any())
            return new List<string>();

        var invalidScopes = new List<string>();
        var activeScopes = await _scopeRepository.GetActiveAsync(ct);
        var validScopeStrings = activeScopes.Select(s => s.ScopeString).ToList();

        foreach (var scope in scopes)
        {
            // Domain rule: admin wildcard is always valid
            if (scope == "admin:*")
                continue;

            // Domain rule: scope must exist in definitions
            if (!validScopeStrings.Contains(scope))
            {
                invalidScopes.Add(scope);
            }
        }

        return invalidScopes;
    }

    /// <summary>
    /// Checks if keyScopes satisfy the required scopes using domain matching rules.
    /// Uses Scope.AnySatisfiesAny for consistent matching across the application.
    /// Matching rules:
    /// - Exact match: "read:properties" satisfies "read:properties"
    /// - Admin wildcard: "admin:*" satisfies any scope
    /// - Resource admin: "admin:properties" satisfies "read:properties", "write:properties", etc.
    /// - Action wildcard: "read:*" satisfies "read:properties", "read:users", etc.
    /// </summary>
    public Task<bool> HasRequiredScopesAsync(List<string> keyScopes, List<string> requiredScopes, CancellationToken ct = default)
    {
        // Use centralized domain logic for scope matching
        var hasRequired = Scope.AnySatisfiesAny(keyScopes ?? new List<string>(), requiredScopes ?? new List<string>());
        return Task.FromResult(hasRequired);
    }
}

