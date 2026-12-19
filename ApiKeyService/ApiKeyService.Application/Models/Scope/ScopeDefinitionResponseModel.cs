namespace ApiKeyService.Application.Models.Scope;

public sealed record ScopeDefinitionResponseModel(
    int Id,
    int ActionId,
    int ResourceId,
    string ScopeString,
    string? Description,
    bool IsWildcard,
    bool IsActive,
    ScopeActionResponseModel? Action = null,
    ScopeResourceResponseModel? Resource = null
);

public sealed record CreateScopeDefinitionRequestModel(
    int ActionId,
    int ResourceId,
    string? Description = null
);

/// <summary>
/// Legacy request model for backwards compatibility.
/// Accepts a scope string directly (e.g., "read:properties").
/// </summary>
public sealed record CreateScopeDefinitionFromStringRequestModel(
    string ScopeString,
    string? Description = null
);
