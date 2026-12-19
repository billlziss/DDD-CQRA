using ContentService.Application.Queries.Configuration;
using Datum.Shared.Api;
using Datum.Shared.Api.TenantResolution;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ContentService.API.Controllers;

/// <summary>
/// Controller for configuration operations.
/// Route: /api/v1
/// </summary>
[ApiController]
[Route("api/v1")]
[RequiresTenant]
public class ConfigurationController : DatumControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<ConfigurationController> _logger;

    public ConfigurationController(IMediator mediator, ILogger<ConfigurationController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Get site configuration (datum_child_api: GET /v1/get-configuration).
    /// </summary>
    [HttpGet("get-configuration")]
    [AllowAnonymous]
    public async Task<IActionResult> GetConfiguration(CancellationToken ct)
    {
        var configurationId = GetConfigurationIdFromHeaders();

        var query = new GetConfigurationQuery { ConfigurationId = configurationId };
        var result = await _mediator.Send(query, ct);
        return ToApiResponse(result);
    }

    private int GetConfigurationIdFromHeaders()
    {
        // Security: Validate ConfigurationId from HttpContext.Items to prevent tampering
        // Check if ConfigurationId was resolved by TenantResolutionMiddleware
        // (only set if X-Activation-Key and X-Site-URL headers were provided)
        if (HttpContext.Items.TryGetValue(TenantResolutionMiddleware.ConfigurationIdKey, out var resolvedConfigId))
        {
            // Security: Validate the value is a positive integer
            if (resolvedConfigId is int resolvedId && resolvedId > 0 && resolvedId <= int.MaxValue)
            {
                return resolvedId;
            }
            else
            {
                // Security: Invalid value detected - log and ignore
                _logger.LogWarning("Invalid ConfigurationId detected in HttpContext.Items: {Value}", resolvedConfigId);
            }
        }

        // Return 0 if not resolved (endpoint may not require tenant resolution)
        return 0;
    }
}
