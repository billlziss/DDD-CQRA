using PropertyService.Application.Models.PropertyPrivacyAccess;
using PropertyService.Application.Queries.PropertyPrivacyAccess;
using Datum.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PropertyService.API.Controllers;

/// <summary>
/// Controller for property privacy level access operations (datum_child_api patterns).
/// Handles property-specific privacy access checks.
/// Route: /api/v1/property-privacy
/// </summary>
[ApiController]
[Route("api/v1/property-privacy")]
public class PropertyPrivacyController : DatumControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<PropertyPrivacyController> _logger;

    public PropertyPrivacyController(IMediator mediator, ILogger<PropertyPrivacyController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Check user's access to property based on privacy level (datum_child_api: POST /v1/check-pdp-privacy-level).
    /// Returns access type: Approved, Pending, Requested, or userNotlogin.
    /// </summary>
    [HttpPost("check")]
    [HttpPost("check-pdp-privacy-level")] // Legacy route for compatibility
    [AllowAnonymous]
    public async Task<IActionResult> CheckPropertyPrivacyAccess(
        [FromBody] CheckPropertyPrivacyAccessRequest request,
        CancellationToken ct)
    {
        // Get user info from claims if authenticated
        int? userId = null;
        string? email = null;
        int? industryRoleId = null;

        if (User.Identity?.IsAuthenticated == true)
        {
            var userIdClaim = User.FindFirst("sub")?.Value ?? User.FindFirst("userId")?.Value;
            if (!string.IsNullOrEmpty(userIdClaim) && int.TryParse(userIdClaim, out var parsedUserId))
            {
                userId = parsedUserId;
            }

            email = User.FindFirst("email")?.Value;

            var industryRoleClaim = User.FindFirst("industryRoleId")?.Value;
            if (!string.IsNullOrEmpty(industryRoleClaim) && int.TryParse(industryRoleClaim, out var parsedRoleId))
            {
                industryRoleId = parsedRoleId;
            }
        }

        // Get configuration ID from header or claims
        var configurationId = GetConfigurationId();
        if (!configurationId.HasValue)
        {
            return BadRequest("Configuration ID is required");
        }

        var query = new CheckPropertyPrivacyAccessQuery
        {
            UserId = userId,
            Email = email,
            IndustryRoleId = industryRoleId,
            PropertyId = request.PropertyId,
            ConfigurationId = configurationId.Value,
            IsRequest = request.IsRequest,
            UserIp = request.UserIp
        };

        var result = await _mediator.Send(query, ct);
        return ToApiResponse(result);
    }

    /// <summary>
    /// Gets the configuration ID from request header or claims.
    /// </summary>
    private int? GetConfigurationId()
    {
        // Try to get from X-Configuration-Id header first
        if (Request.Headers.TryGetValue("X-Configuration-Id", out var headerValue) &&
            int.TryParse(headerValue.FirstOrDefault(), out var configId))
        {
            return configId;
        }

        // Try ConfigurationId header (legacy)
        if (Request.Headers.TryGetValue("ConfigurationId", out var legacyHeaderValue) &&
            int.TryParse(legacyHeaderValue.FirstOrDefault(), out var legacyConfigId))
        {
            return legacyConfigId;
        }

        // Try to get from claims
        var configClaim = User.FindFirst("configurationId")?.Value;
        if (!string.IsNullOrEmpty(configClaim) && int.TryParse(configClaim, out var claimConfigId))
        {
            return claimConfigId;
        }

        return null;
    }
}
