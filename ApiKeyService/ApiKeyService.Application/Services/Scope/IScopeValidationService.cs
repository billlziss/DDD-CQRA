namespace ApiKeyService.Application.Services;

/// <summary>
/// Application service interface for scope validation.
/// Requires repository access, so it belongs in the Application layer, not Domain.
/// </summary>
public interface IScopeValidationService
{
    /// <summary>
    /// Validates that scopes exist in scope definitions.
    /// Returns list of invalid scopes.
    /// </summary>
    Task<List<string>> ValidateScopesAsync(List<string> scopes, CancellationToken ct = default);

    /// <summary>
    /// Checks if keyScopes satisfy the required scopes using domain matching rules.
    /// </summary>
    Task<bool> HasRequiredScopesAsync(List<string> keyScopes, List<string> requiredScopes, CancellationToken ct = default);
}
