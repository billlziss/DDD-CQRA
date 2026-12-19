namespace ApiKeyService.Application.Models.Scope;

public sealed record ScopeResourceResponseModel(
    int Id,
    string Code,
    string Name,
    string? Description,
    int DisplayOrder,
    bool IsActive
);

public sealed record CreateScopeResourceRequestModel(
    string Code,
    string Name,
    string? Description = null,
    int DisplayOrder = 0
);

public sealed record UpdateScopeResourceRequestModel(
    string Name,
    string? Description,
    int DisplayOrder
);
