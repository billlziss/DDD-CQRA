using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Datum.Shared.Api.TenantResolution;

/// <summary>
/// Action filter attribute that enforces valid tenant credentials.
/// Returns 401 Unauthorized if:
///   - X-Activation-Key and X-Site-URL headers were provided but did not resolve to a valid tenant, OR
///   - X-Activation-Key and X-Site-URL headers were not provided at all.
/// Apply at controller or action level on any endpoint that requires multi-tenant context.
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Method)]
public class RequiresTenantAttribute : Attribute, IAsyncActionFilter
{
    public async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {
        var items = context.HttpContext.Items;

        // Headers were provided but AuthService rejected them (invalid key or site URL)
        if (items.ContainsKey(TenantResolutionMiddleware.ResolutionFailedKey))
        {
            context.Result = new ObjectResult(
                ApiResponse.Error("Invalid tenant credentials: X-Activation-Key or X-Site-URL is not recognized"))
            {
                StatusCode = StatusCodes.Status401Unauthorized
            };
            return;
        }

        // Headers were not provided — tenant context is required for this endpoint
        if (!items.ContainsKey(TenantResolutionMiddleware.ConfigurationIdKey))
        {
            context.Result = new ObjectResult(
                ApiResponse.Error("Tenant credentials required: X-Activation-Key and X-Site-URL headers must be provided"))
            {
                StatusCode = StatusCodes.Status401Unauthorized
            };
            return;
        }

        await next();
    }
}
