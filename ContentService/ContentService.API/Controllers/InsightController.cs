using ContentService.Application.Commands.Insights;
using ContentService.Application.Models;
using ContentService.Application.Queries.Insights;
using Datum.Shared.Api;
using Datum.Shared.Api.TenantResolution;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ContentService.API.Controllers;

/// <summary>
/// Controller for insight/content operations.
/// Route: /api/v1/insights
/// </summary>
[ApiController]
[Route("api/v1")]
[RequiresTenant]
public class InsightController : DatumControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<InsightController> _logger;

    public InsightController(IMediator mediator, ILogger<InsightController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Get paginated insight listing (datum_child_api: POST /v1/insight-listing).
    /// </summary>
    [HttpPost("insight-listing")]
    [AllowAnonymous]
    public async Task<IActionResult> GetInsightListing([FromBody] InsightListingRequestModel? request, CancellationToken ct)
    {
        var configurationId = GetConfigurationIdFromHeaders();

        var query = new GetInsightListingQuery
        {
            ConfigurationId = configurationId,
            Category = request?.Category,
            Page = request?.Page ?? 1,
            PageSize = request?.PageSize ?? 9
        };

        var result = await _mediator.Send(query, ct);
        return ToApiResponse(result);
    }

    /// <summary>
    /// Get available insight categories (datum_child_api: POST /v1/insight-categories).
    /// </summary>
    [HttpPost("insight-categories")]
    [AllowAnonymous]
    public async Task<IActionResult> GetInsightCategories(CancellationToken ct)
    {
        var configurationId = GetConfigurationIdFromHeaders();

        var query = new GetInsightCategoriesQuery { ConfigurationId = configurationId };
        var result = await _mediator.Send(query, ct);

        if (!result.IsSuccess)
        {
            return ToApiResponse(result);
        }

        var transformedData = result.Value?.Select(c => new { Category = c });
        return ApiOk(transformedData);
    }

    /// <summary>
    /// Get a single insight page (datum_child_api: POST /v1/insight-page).
    /// </summary>
    [HttpPost("insight-page")]
    [AllowAnonymous]
    public async Task<IActionResult> GetInsightPage([FromBody] InsightPageRequestModel? request, CancellationToken ct)
    {
        var configurationId = GetConfigurationIdFromHeaders();
        var userId = GetUserIdFromClaims();

        var query = new GetInsightPageQuery
        {
            ConfigurationId = configurationId,
            InsightId = request?.InsightId,
            IsInsightView = request?.IsInsightView ?? false,
            Device = request?.Device,
            UserIP = request?.IP ?? HttpContext.Connection.RemoteIpAddress?.ToString(),
            UserId = userId
        };

        var result = await _mediator.Send(query, ct);
        return ToApiResponse(result);
    }

    /// <summary>
    /// Track insight document download (datum_child_api: POST /v1/insight-doc-tracking).
    /// </summary>
    [HttpPost("insight-doc-tracking")]
    [AllowAnonymous]
    public async Task<IActionResult> TrackInsightDocument([FromBody] InsightDocumentTrackingRequestModel request, CancellationToken ct)
    {
        var configurationId = GetConfigurationIdFromHeaders();
        var userId = GetUserIdFromClaims();

        var command = new TrackInsightDocumentCommand
        {
            InsightId = request.InsightId,
            UserId = userId,
            UserIP = HttpContext.Connection.RemoteIpAddress?.ToString(),
            ConfigurationId = configurationId
        };

        var result = await _mediator.Send(command, ct);
        return ToApiResponse(result);
    }

    /// <summary>
    /// Get related insights (datum_child_api: POST /v1/related_insights).
    /// </summary>
    [HttpPost("related_insights")]
    [AllowAnonymous]
    public async Task<IActionResult> GetRelatedInsights([FromBody] RelatedInsightsRequestModel? request, CancellationToken ct)
    {
        var configurationId = GetConfigurationIdFromHeaders();

        var query = new GetRelatedInsightsQuery
        {
            ConfigurationId = configurationId,
            Category = request?.Category,
            ExcludeInsightId = request?.InsightId ?? 0
        };

        var result = await _mediator.Send(query, ct);
        return ToApiResponse(result);
    }

    /// <summary>
    /// Get featured insights (datum_child_api: POST /v1/featured-insights).
    /// </summary>
    [HttpPost("featured-insights")]
    [AllowAnonymous]
    public async Task<IActionResult> GetFeaturedInsights(CancellationToken ct)
    {
        var configurationId = GetConfigurationIdFromHeaders();

        var query = new GetFeaturedInsightsQuery { ConfigurationId = configurationId };
        var result = await _mediator.Send(query, ct);
        return ToApiResponse(result);
    }

    /// <summary>
    /// Get non-hosted insight redirect URL (datum_child_api: POST /v1/nonhosted-insights).
    /// </summary>
    [HttpPost("nonhosted-insights")]
    [AllowAnonymous]
    public async Task<IActionResult> GetNonHostedInsight([FromBody] NonHostedInsightRequestModel? request, CancellationToken ct)
    {
        var configurationId = GetConfigurationIdFromHeaders();
        var userId = GetUserIdFromClaims();

        var command = new CreateNonHostedInsightRedirectCommand
        {
            HashId = request?.HashId,
            UserId = userId,
            UserIP = request?.IP ?? HttpContext.Connection.RemoteIpAddress?.ToString(),
            ConfigurationId = configurationId
        };

        var result = await _mediator.Send(command, ct);
        return ToApiResponse(result);
    }

    /// <summary>
    /// Check insight page token (datum_child_api: POST /v1/check-insights-page).
    /// </summary>
    [HttpPost("check-insights-page")]
    [AllowAnonymous]
    public async Task<IActionResult> CheckInsightPage([FromBody] CheckInsightPageRequestModel? request, CancellationToken ct)
    {
        var userId = GetUserIdFromClaims();

        var query = new CheckInsightPageTokenQuery
        {
            Token = request?.Token,
            CurrentUserId = userId
        };

        var result = await _mediator.Send(query, ct);
        return ToApiResponse(result);
    }

    /// <summary>
    /// Track insights page view (datum_child_api: POST /v1/insights-page-view).
    /// </summary>
    [HttpPost("insights-page-view")]
    [AllowAnonymous]
    public async Task<IActionResult> TrackInsightsPageView([FromBody] InsightsPageViewRequestModel request, CancellationToken ct)
    {
        // Security: Use tenant resolution instead of accepting ConfigurationId from request body
        // This prevents clients from bypassing tenant validation
        var configurationId = GetConfigurationIdFromHeaders();
        
        var command = new TrackInsightPageViewCommand
        {
            InsightId = request.InsightId,
            UserId = request.UserId ?? GetUserIdFromClaims(),
            UserIP = request.IP ?? HttpContext.Connection.RemoteIpAddress?.ToString(),
            Device = request.Device,
            ConfigurationId = configurationId, // Security: From tenant resolution, not request body
            HostedConfigurationId = request.HostedConfigurationId, // Note: This may need validation if user-provided
            IsNonHosted = request.Nonhost
        };

        var result = await _mediator.Send(command, ct);

        if (!result.IsSuccess)
        {
            return ToApiResponse(result);
        }

        return ApiOk(new { type = "same" });
    }

    /// <summary>
    /// Check user insight page access (datum_child_api: POST /v1/insight-page-access).
    /// </summary>
    [HttpPost("insight-page-access")]
    [AllowAnonymous]
    public async Task<IActionResult> CheckInsightPageAccess([FromBody] InsightPageAccessRequestModel? request, CancellationToken ct)
    {
        var configurationId = GetConfigurationIdFromHeaders();
        var userId = GetUserIdFromClaims();
        var email = GetUserEmailFromClaims();
        var industryRoleId = GetIndustryRoleIdFromClaims();

        var query = new CheckInsightPageAccessQuery
        {
            ConfigurationId = configurationId,
            UserId = userId,
            Email = email,
            IndustryRoleId = industryRoleId,
            IsRequest = request?.IsRequest ?? false
        };

        var result = await _mediator.Send(query, ct);
        return ToApiResponse(result);
    }

    /// <summary>
    /// Get preview insight (datum_child_api: POST /v1/preview-insights).
    /// </summary>
    [HttpPost("preview-insights")]
    [AllowAnonymous]
    public async Task<IActionResult> GetPreviewInsight([FromBody] PreviewInsightRequestModel? request, CancellationToken ct)
    {
        var configurationId = GetConfigurationIdFromHeaders();

        var query = new GetPreviewInsightQuery
        {
            HashId = request?.HashId,
            ConfigurationId = configurationId
        };

        var result = await _mediator.Send(query, ct);
        return ToApiResponse(result);
    }

    /// <summary>
    /// Share insight via email (datum_child_api: POST /v1/insights-sharing-email).
    /// </summary>
    [HttpPost("insights-sharing-email")]
    [AllowAnonymous]
    public async Task<IActionResult> ShareInsightEmail([FromBody] ShareInsightEmailRequest request, CancellationToken ct)
    {
        var configurationId = GetConfigurationIdFromHeaders();

        var command = new ShareInsightEmailCommand
        {
            InsightId = request.PropertyId, // Note: datum_child_api uses 'property_id' for insight ID
            ShareEmail = request.ShareEmail,
            YourEmail = request.YourEmail,
            YourName = request.YourName,
            Subject = request.Subject,
            Message = request.Message,
            InsightUrl = request.InsightsData?.Url,
            ConfigurationId = configurationId
        };

        var result = await _mediator.Send(command, ct);
        
        // Match datum_child_api response format
        if (result.IsSuccess)
        {
            return Ok(new
            {
                status = "success",
                message = result.Value!.Message,
                errors = new string[] { },
                data = new { }
            });
        }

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

    private int? GetUserIdFromClaims()
    {
        var userIdClaim = User.FindFirst("sub")?.Value ?? User.FindFirst("userId")?.Value;
        if (!string.IsNullOrEmpty(userIdClaim) && int.TryParse(userIdClaim, out var userId))
        {
            return userId;
        }
        return null;
    }

    private string? GetUserEmailFromClaims()
    {
        return User.FindFirst("email")?.Value;
    }

    private int? GetIndustryRoleIdFromClaims()
    {
        var roleIdClaim = User.FindFirst("industryRoleId")?.Value;
        if (!string.IsNullOrEmpty(roleIdClaim) && int.TryParse(roleIdClaim, out var roleId))
        {
            return roleId;
        }
        return null;
    }
}

/// <summary>
/// Request model for sharing insight via email.
/// </summary>
public class ShareInsightEmailRequest
{
    public int PropertyId { get; set; } // Insight ID (datum_child_api uses 'property_id')
    public string ShareEmail { get; set; } = string.Empty;
    public string YourEmail { get; set; } = string.Empty;
    public string YourName { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public InsightData? InsightsData { get; set; }
}

/// <summary>
/// Insight data model.
/// </summary>
public class InsightData
{
    public string? Url { get; set; }
}
