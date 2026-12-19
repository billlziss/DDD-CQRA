namespace ApiKeyService.Application.Models.ApiKey;

public sealed record ApiKeyCreateRequestModel(
    string Label,
    List<string> Scopes,
    DateTime? ExpiresAt = null
);
