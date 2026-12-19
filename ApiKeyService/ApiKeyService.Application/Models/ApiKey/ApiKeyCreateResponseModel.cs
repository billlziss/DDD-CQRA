namespace ApiKeyService.Application.Models.ApiKey;

public sealed record ApiKeyCreateResponseModel(
    int Id,
    string Label,
    string PlaintextKey,
    List<string> Scopes,
    DateTime CreatedAt,
    DateTime? ExpiresAt
);
