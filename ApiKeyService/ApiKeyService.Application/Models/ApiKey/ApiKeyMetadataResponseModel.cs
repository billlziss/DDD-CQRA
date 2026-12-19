namespace ApiKeyService.Application.Models.ApiKey;

public sealed record ApiKeyMetadataResponseModel(
    int Id,
    string Label,
    int UserId,
    List<string> Scopes,
    DateTime CreatedAt,
    DateTime? ExpiresAt,
    DateTime? LastUsedAt,
    DateTime? RevokedAt,
    bool IsActive,
    bool IsExpired,
    bool IsRevoked
);
