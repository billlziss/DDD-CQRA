using ContentService.Application.Queries.Common;
using Datum.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ContentService.API.Controllers;

/// <summary>
/// Controller for common/static data operations (datum_child_api patterns).
/// Route: /api/v1/common
/// </summary>
[ApiController]
[Route("api/v1/common")]
public class CommonController : DatumControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<CommonController> _logger;

    public CommonController(IMediator mediator, ILogger<CommonController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Get all static data (datum_child_api: GET /v1/get-static-data).
    /// Returns exchange statuses, industry roles, broker types, investor types, and space needs.
    /// </summary>
    [HttpGet("static-data")]
    [HttpGet("get-static-data")] // Legacy route for compatibility
    [AllowAnonymous]
    public async Task<IActionResult> GetStaticData(CancellationToken ct)
    {
        var query = new GetStaticDataQuery();
        var result = await _mediator.Send(query, ct);
        return ToApiResponse(result);
    }

    /// <summary>
    /// Get acquisition criteria types (states) with subtypes (cities) filtered by region.
    /// (datum_child_api: POST /v1/getStateCityBaseOnPrefferedRegion)
    /// </summary>
    [HttpPost("region-criteria")]
    [HttpPost("getStateCityBaseOnPrefferedRegion")] // Legacy route for compatibility
    [AllowAnonymous]
    public async Task<IActionResult> GetRegionCriteria([FromBody] GetRegionCriteriaRequest request, CancellationToken ct)
    {
        var query = new GetRegionCriteriaQuery { RegionIds = request.RegionIds };
        var result = await _mediator.Send(query, ct);
        return ToApiResponse(result);
    }
}

/// <summary>
/// Request model for GetRegionCriteria endpoint.
/// </summary>
public class GetRegionCriteriaRequest
{
    public List<int>? RegionIds { get; set; }
}
