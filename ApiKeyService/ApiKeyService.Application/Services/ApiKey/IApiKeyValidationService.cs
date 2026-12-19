using ApiKeyService.Application.Models.Auth;

namespace ApiKeyService.Application.Services;

/// <summary>
/// Service for validating API keys.
/// Handles caching, hashing, database lookup, and usage tracking.
/// </summary>
public interface IApiKeyValidationService
{
    /// <summary>
    /// Validates an API key and returns the validation result.
    /// </summary>
    /// <param name="plaintextKey">The plaintext API key to validate</param>
    /// <param name="ct">Cancellation token</param>
    /// <returns>Result containing validation details or an error</returns>
    Task<Result<ApiKeyValidationResult>> ValidateAsync(string plaintextKey, CancellationToken ct = default);
}
