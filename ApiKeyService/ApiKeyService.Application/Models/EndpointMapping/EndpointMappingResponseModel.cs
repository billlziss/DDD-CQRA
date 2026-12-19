namespace ApiKeyService.Application.Models.EndpointMapping;

public sealed record EndpointMappingResponseModel(
    int Id,
    string HttpMethod,
    string Route,
    List<string> RequiredScopes,
    bool IsActive,
    DateTime CreatedAt
);
