namespace ApiKeyService.Application.Models.ApiKey;

/// <summary>
/// Minimal result returned from CreateApiKey and RotateApiKey commands.
/// Per CQRS, commands should return minimal data - only ID and the plaintext key
/// (which must be returned since it's generated but never stored).
/// Use GetApiKeyById query to retrieve full metadata.
/// </summary>
public sealed record ApiKeyCreatedResult(
    int Id,
    string PlaintextKey
);
