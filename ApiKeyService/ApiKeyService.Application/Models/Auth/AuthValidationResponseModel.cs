namespace ApiKeyService.Application.Models.Auth;

public sealed record AuthValidationResponseModel(
    bool IsValid,
    bool HasAccess,
    int? UserId,
    List<string> KeyScopes,
    List<string> RequiredScopes,
    string? ErrorMessage
);
