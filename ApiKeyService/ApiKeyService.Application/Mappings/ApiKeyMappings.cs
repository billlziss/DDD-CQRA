using ApiKeyService.Application.Models;
using ApiKeyService.Domain.Entities;

namespace ApiKeyService.Application.Mappings;

public static class ApiKeyMappings
{
    public static ApiKeyCreateResponseModel ToCreateResponse(
        this ApiKey apiKey,
        string plaintextKey,
        List<string> scopes)
    {
        return new ApiKeyCreateResponseModel(
            Id: apiKey.Id.Value,
            Label: apiKey.Label,
            PlaintextKey: plaintextKey,
            Scopes: scopes,
            CreatedAt: apiKey.CreatedAt,
            ExpiresAt: apiKey.ExpiresAt
        );
    }

    public static ApiKeyMetadataResponseModel ToMetadataResponse(this ApiKey apiKey)
    {
        return new ApiKeyMetadataResponseModel(
            Id: apiKey.Id.Value,
            Label: apiKey.Label,
            UserId: apiKey.UserId.Value,
            Scopes: apiKey.Scopes.Select(s => s.Value).ToList(),
            CreatedAt: apiKey.CreatedAt,
            ExpiresAt: apiKey.ExpiresAt,
            LastUsedAt: apiKey.LastUsedAt,
            RevokedAt: apiKey.RevokedAt,
            IsActive: apiKey.IsActive,
            IsExpired: apiKey.IsExpired,
            IsRevoked: apiKey.IsRevoked
        );
    }
}

