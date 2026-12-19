namespace ApiKeyService.Application.Models.ApiKey;

/// <summary>
/// Request model for API key validation endpoint.
/// ApiKey is optional because it can be provided via X-API-Key header instead.
/// </summary>
public sealed record ValidateApiKeyRequestModel(
    string? ApiKey
);

