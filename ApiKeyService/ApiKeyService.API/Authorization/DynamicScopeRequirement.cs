using Microsoft.AspNetCore.Authorization;

namespace ApiKeyService.API.Authorization;

/// <summary>
/// Authorization requirement for dynamic scope checking.
/// Used with DynamicScopeAuthorizationHandler to enforce API key scopes.
/// </summary>
public class DynamicScopeRequirement : IAuthorizationRequirement
{
}

