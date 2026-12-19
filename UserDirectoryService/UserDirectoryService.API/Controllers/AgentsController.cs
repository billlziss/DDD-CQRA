using Datum.Shared.Api;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UserDirectoryService.Application.Interfaces;
using UserDirectoryService.Application.Models;

namespace UserDirectoryService.API.Controllers;

/// <summary>
/// Controller for agent directory queries.
/// All endpoints are anonymous — this service is for internal microservice use only.
/// </summary>
[ApiController]
[Route("api/v1/agents")]
[AllowAnonymous]
public class AgentsController : DatumControllerBase
{
    private readonly IAgentQueryRepository _repository;
    private readonly ILogger<AgentsController> _logger;

    public AgentsController(IAgentQueryRepository repository, ILogger<AgentsController> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    /// <summary>
    /// Gets agents for a configuration with website visibility filters.
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> GetAgentsByConfigurationId(
        [FromQuery] int configurationId,
        [FromQuery] bool? orderByTitle = null,
        [FromQuery] bool? orderAZRetail = null,
        CancellationToken ct = default)
    {
        if (configurationId <= 0)
            return BadRequest(new ErrorResponse("configurationId is required"));

        var result = await _repository.GetByConfigurationIdAsync(configurationId, orderByTitle, orderAZRetail, ct);
        return Ok(result);
    }

    /// <summary>
    /// Gets agents for child site with optional user type filter and limit.
    /// </summary>
    [HttpGet("child-site")]
    public async Task<IActionResult> GetAgentsByChildSite(
        [FromQuery] int configurationId,
        [FromQuery] int? userTypeId = null,
        [FromQuery] int? limit = null,
        [FromQuery] bool? rikiSuperAdmin = null,
        CancellationToken ct = default)
    {
        if (configurationId <= 0)
            return BadRequest(new ErrorResponse("configurationId is required"));

        var (agents, superAdmin) = await _repository.GetByChildSiteAsync(configurationId, userTypeId, limit, rikiSuperAdmin, ct);
        return Ok(new GetAgentsByChildSiteResponse { Agents = agents, SuperAdmin = superAdmin });
    }

    /// <summary>
    /// Gets an agent by username.
    /// </summary>
    [HttpGet("by-username/{username}")]
    public async Task<IActionResult> GetAgentByUsername(
        string username,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(username))
            return BadRequest(new ErrorResponse("username is required"));

        var result = await _repository.GetByUsernameAsync(username, ct);

        if (result == null)
            return NotFound(new ErrorResponse("Agent not found"));

        return Ok(result);
    }

    /// <summary>
    /// Gets multiple agents by their user IDs.
    /// </summary>
    [HttpPost("by-ids")]
    public async Task<IActionResult> GetAgentsByIds(
        [FromBody] GetAgentsByIdsRequest request,
        CancellationToken ct = default)
    {
        if (request?.UserIds == null || !request.UserIds.Any())
            return Ok(Enumerable.Empty<object>());

        var result = await _repository.GetByIdsAsync(request.UserIds, ct);
        return Ok(result);
    }

    /// <summary>
    /// Gets admin user IDs for a configuration.
    /// </summary>
    [HttpGet("admin-ids")]
    public async Task<IActionResult> GetAdminUserIds(
        [FromQuery] int configurationId,
        CancellationToken ct = default)
    {
        if (configurationId <= 0)
            return BadRequest(new ErrorResponse("configurationId is required"));

        var result = await _repository.GetAdminUserIdsAsync(configurationId, ct);
        return Ok(result);
    }

    /// <summary>
    /// Gets IDs of users recently modified, based on UserWatermark change tracking.
    /// Used by PropertyService to determine which users need re-indexing.
    /// </summary>
    [HttpGet("recently-modified")]
    public async Task<IActionResult> GetRecentlyModifiedUserIds(
        [FromQuery] int sinceMinutes = 5,
        CancellationToken ct = default)
    {
        var result = await _repository.GetRecentlyModifiedUserIdsAsync(sinceMinutes, ct);
        return Ok(result);
    }
}
