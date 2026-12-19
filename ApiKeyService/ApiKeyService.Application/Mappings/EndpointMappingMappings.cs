using ApiKeyService.Application.Models;
using ApiKeyService.Domain.Entities;

namespace ApiKeyService.Application.Mappings;

public static class EndpointMappingMappings
{
    public static EndpointMappingResponseModel ToResponse(this EndpointScopeMapping mapping)
    {
        return new EndpointMappingResponseModel(
            Id: mapping.Id.Value,
            HttpMethod: mapping.HttpMethod.Value,
            Route: mapping.Route.Value,
            RequiredScopes: mapping.RequiredScopes.Select(s => s.Value).ToList(),
            IsActive: mapping.IsActive,
            CreatedAt: mapping.CreatedAt
        );
    }
}

