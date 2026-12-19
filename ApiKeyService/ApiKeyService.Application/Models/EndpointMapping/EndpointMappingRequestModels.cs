namespace ApiKeyService.Application.Models.EndpointMapping;

public sealed record CreateEndpointMappingRequestModel(
    string HttpMethod,
    string Route,
    List<string> RequiredScopes
);

public sealed record UpdateEndpointMappingRequestModel(
    List<string> RequiredScopes
);
