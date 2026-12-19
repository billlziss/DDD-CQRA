namespace ApiKeyService.Application.Models.ApiKey;

public sealed record ApiKeyValidationResponseModel(
    bool IsValid,
    int? UserId,
    int ApiKeyId,
    List<string> Scopes,
    string? ErrorMessage
);
