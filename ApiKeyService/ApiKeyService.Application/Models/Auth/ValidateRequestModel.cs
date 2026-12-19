namespace ApiKeyService.Application.Models.Auth;

public sealed record ValidateRequestModel(
    string ApiKey,
    string HttpMethod,
    string Route
);
