using Datum.Shared.Api;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StaticDataService.Application.Services;

namespace StaticDataService.API.Controllers;

[ApiController]
[Route("api/v1/common")]
public class CommonController : ControllerBase
{
    private readonly IStaticDataService _staticDataService;

    public CommonController(IStaticDataService staticDataService)
    {
        _staticDataService = staticDataService;
    }

    [HttpGet("static-data")]
    [AllowAnonymous]
    public async Task<IActionResult> GetStaticData(CancellationToken ct)
    {
        var result = await _staticDataService.GetStaticDataAsync(ct);
        result.ThrowOnFailure();
        return Ok(result.Value);
    }

    [HttpPost("region-criteria")]
    [AllowAnonymous]
    public async Task<IActionResult> GetRegionCriteria([FromBody] GetRegionCriteriaRequest request, CancellationToken ct)
    {
        var result = await _staticDataService.GetRegionCriteriaAsync(request.RegionIds, ct);
        result.ThrowOnFailure();
        return Ok(result.Value);
    }
}

public class GetRegionCriteriaRequest
{
    public List<int>? RegionIds { get; set; }
}
