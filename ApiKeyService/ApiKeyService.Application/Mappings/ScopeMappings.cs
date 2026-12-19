using ApiKeyService.Application.Models.Scope;
using ApiKeyService.Domain.Entities;

namespace ApiKeyService.Application.Mappings;

public static class ScopeMappings
{
    public static ScopeActionResponseModel ToResponse(this ScopeAction action)
    {
        return new ScopeActionResponseModel(
            Id: action.Id.Value,
            Code: action.Code,
            Name: action.Name,
            Description: action.Description,
            DisplayOrder: action.DisplayOrder,
            IsActive: action.IsActive
        );
    }

    public static ScopeResourceResponseModel ToResponse(this ScopeResource resource)
    {
        return new ScopeResourceResponseModel(
            Id: resource.Id.Value,
            Code: resource.Code,
            Name: resource.Name,
            Description: resource.Description,
            DisplayOrder: resource.DisplayOrder,
            IsActive: resource.IsActive
        );
    }

    public static ScopeDefinitionResponseModel ToResponse(this ScopeDefinition scope)
    {
        return new ScopeDefinitionResponseModel(
            Id: scope.Id.Value,
            ActionId: scope.ActionId?.Value ?? 0,
            ResourceId: scope.ResourceId?.Value ?? 0,
            ScopeString: scope.ScopeString,
            Description: scope.Description,
            IsWildcard: scope.IsWildcard,
            IsActive: scope.IsActive
        );
    }

    public static ScopeDefinitionResponseModel ToResponse(
        this ScopeDefinition scope,
        ScopeAction? action,
        ScopeResource? resource)
    {
        return new ScopeDefinitionResponseModel(
            Id: scope.Id.Value,
            ActionId: scope.ActionId?.Value ?? 0,
            ResourceId: scope.ResourceId?.Value ?? 0,
            ScopeString: scope.ScopeString,
            Description: scope.Description,
            IsWildcard: scope.IsWildcard,
            IsActive: scope.IsActive,
            Action: action?.ToResponse(),
            Resource: resource?.ToResponse()
        );
    }
}
