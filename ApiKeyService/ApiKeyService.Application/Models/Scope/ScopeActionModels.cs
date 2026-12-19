namespace ApiKeyService.Application.Models.Scope;

public sealed record ScopeActionResponseModel(
    int Id,
    string Code,
    string Name,
    string? Description,
    int DisplayOrder,
    bool IsActive
);

public sealed record CreateScopeActionRequestModel(
    string Code,
    string Name,
    string? Description = null,
    int DisplayOrder = 0
);

public sealed record UpdateScopeActionRequestModel(
    string Name,
    string? Description,
    int DisplayOrder
);
