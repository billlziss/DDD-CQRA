using Microsoft.Extensions.Options;

namespace ApiKeyService.Infrastructure.Settings;

/// <summary>
/// Application settings for API Key authentication.
/// Matches datum_api Datum.Shared.Configs.ApiKeyConfig for compatibility.
/// </summary>
public class ApiKeyConfig
{
    /// <summary>
    /// Configuration section name in appsettings.json.
    /// Must match datum_api for consistency.
    /// </summary>
    public const string SectionName = "ApiKey";

    /// <summary>
    /// KeyVault section name for secrets (shared with JwtConfig in datum_api).
    /// </summary>
    public const string KeyVaultSectionName = "Authentication";

    /// <summary>
    /// KeyVault key name for the API key salt.
    /// </summary>
    public const string KeyVaultApiKeySalt = "ApiKeySalt";

    /// <summary>
    /// Key prefix (default: "dk_" for "datum key").
    /// Must match datum_api default.
    /// </summary>
    public string KeyPrefix { get; set; } = "dk_";

    /// <summary>
    /// Key length in characters (default: 43).
    /// Must match datum_api default.
    /// </summary>
    public int KeyLength { get; set; } = 43;

    /// <summary>
    /// Fixed salt for Argon2id hashing (base64 encoded).
    /// CRITICAL: Never change this after keys are created.
    /// Must be configured via Key Vault or environment variable.
    /// </summary>
    public string Salt { get; set; } = string.Empty;

    /// <summary>
    /// Header name for API key (default: "X-API-Key").
    /// </summary>
    public string HeaderName { get; set; } = "X-API-Key";

    /// <summary>
    /// Cache expiration for validated API keys in minutes.
    /// </summary>
    public int CacheExpirationMinutes { get; set; } = 5;

    /// <summary>
    /// Batch size for usage tracker before flushing.
    /// </summary>
    public int UsageTrackerBatchSize { get; set; } = 100;

    /// <summary>
    /// Interval in seconds for usage tracker to flush data.
    /// </summary>
    public int UsageTrackerFlushIntervalSeconds { get; set; } = 30;
}

public class ApiKeyConfigValidator : IValidateOptions<ApiKeyConfig>
{
    public ValidateOptionsResult Validate(string? name, ApiKeyConfig options)
    {
        if (string.IsNullOrWhiteSpace(options.Salt))
        {
            return ValidateOptionsResult.Fail(
                "ApiKey:Salt is required. Configure via Key Vault (Authentication:ApiKeySalt) or environment variable.");
        }

        if (options.Salt.Length < 32)
        {
            return ValidateOptionsResult.Fail(
                "ApiKey:Salt must be at least 32 characters for security.");
        }

        if (options.KeyLength < 16 || options.KeyLength > 64)
        {
            return ValidateOptionsResult.Fail(
                "ApiKey:KeyLength must be between 16 and 64.");
        }

        if (string.IsNullOrWhiteSpace(options.KeyPrefix))
        {
            return ValidateOptionsResult.Fail(
                "ApiKey:KeyPrefix cannot be empty.");
        }

        return ValidateOptionsResult.Success;
    }
}

