using ApiKeyService.Domain.Entities;

namespace ApiKeyService.Application.Services;

/// <summary>
/// Service for authorizing access to API key resources.
/// Consolidates the common pattern of: fetch -> existence check -> ownership check.
/// </summary>
public interface IApiKeyAuthorizationService
{
    /// <summary>
    /// Authorizes access to an API key for a specific user.
    /// Returns the API key if found and the user has permission, otherwise returns an appropriate error result.
    /// </summary>
    /// <param name="apiKeyId">The API key ID to authorize access to</param>
    /// <param name="userId">The user ID requesting access</param>
    /// <param name="operation">The operation being performed (for error messages)</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Result containing the API key or an error</returns>
    Task<Result<ApiKey>> AuthorizeAccessAsync(int apiKeyId, int userId, string operation, CancellationToken ct = default);
}
