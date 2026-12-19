namespace Datum.Shared.Api.Authentication;

/// <summary>
/// Abstraction for API key validation.
/// Implement this interface to provide API key validation logic.
/// </summary>
public interface IApiKeyValidator
{
    /// <summary>
    /// Validates an API key and returns the validation result.
    /// </summary>
    /// <param name="apiKey">The API key to validate.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Validation result containing user info and scopes if valid.</returns>
    Task<ApiKeyValidationResult> ValidateAsync(string apiKey, CancellationToken cancellationToken = default);
}

/// <summary>
/// Result of API key validation.
/// </summary>
public class ApiKeyValidationResult
{
    public bool IsValid { get; set; }
    public int? UserId { get; set; }
    /// <summary>
    /// API Key ID as string for flexibility (supports int, Guid, or other ID types).
    /// </summary>
    public string ApiKeyId { get; set; } = string.Empty;
    public IList<string>? Scopes { get; set; }
    public string? Error { get; set; }

    public static ApiKeyValidationResult Success(int? userId, string apiKeyId, IList<string>? scopes = null)
    {
        return new ApiKeyValidationResult
        {
            IsValid = true,
            UserId = userId,
            ApiKeyId = apiKeyId,
            Scopes = scopes
        };
    }

    public static ApiKeyValidationResult Failed(string error)
    {
        return new ApiKeyValidationResult
        {
            IsValid = false,
            Error = error
        };
    }
}
