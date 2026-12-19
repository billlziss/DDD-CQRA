using PropertyService.Application.Queries.Agent;
using Datum.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PropertyService.API.Controllers;

/// <summary>
/// Controller for agent operations.
/// Route: /api/v1/agents
/// </summary>
[ApiController]
[Route("api/v1/agents")]
public class AgentController : DatumControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<AgentController> _logger;

    public AgentController(IMediator mediator, ILogger<AgentController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Get all agents for a configuration (datum_child_api: GET /v1/get-agent).
    /// </summary>
    [HttpGet("")]
    [HttpGet("get-agent")] // Legacy route
    [AllowAnonymous]
    public async Task<IActionResult> GetAgents(
        [FromQuery] int configurationId,
        [FromQuery] bool? order = null,
        [FromQuery] bool? orderAZRetail = null,
        CancellationToken ct = default)
    {
        var query = new GetAgentsQuery
        {
            ConfigurationId = configurationId,
            Order = order,
            OrderAZRetail = orderAZRetail
        };

        var result = await _mediator.Send(query, ct);
        return ToApiResponse(result);
    }

    /// <summary>
    /// Get an agent by username (datum_child_api: GET /v1/show-agent).
    /// </summary>
    [HttpGet("{username}")]
    [HttpGet("show-agent")] // Legacy route
    [AllowAnonymous]
    public async Task<IActionResult> GetAgentByUsername(
        [FromRoute] string? username = null,
        [FromQuery] string? usernameQuery = null,
        [FromQuery] int configurationId = 0,
        CancellationToken ct = default)
    {
        var usernameValue = username ?? usernameQuery;
        if (string.IsNullOrEmpty(usernameValue))
        {
            return BadRequest("Username is required");
        }

        var query = new GetAgentByUsernameQuery
        {
            Username = usernameValue,
            ConfigurationId = configurationId
        };

        var result = await _mediator.Send(query, ct);
        return ToApiResponse(result);
    }

    /// <summary>
    /// Get agents for child site (datum_child_api: GET /v1/get-agent-child-site).
    /// </summary>
    [HttpGet("child-site")]
    [HttpGet("get-agent-child-site")] // Legacy route
    [AllowAnonymous]
    public async Task<IActionResult> GetAgentsChildSite(
        [FromQuery] int configurationId,
        [FromQuery] int? userTypeId = null,
        [FromQuery] int? limit = null,
        [FromQuery(Name = "riki_super_admin")] string? rikiSuperAdmin = null,
        CancellationToken ct = default)
    {
        var query = new GetAgentsChildSiteQuery
        {
            ConfigurationId = configurationId,
            UserTypeId = userTypeId,
            Limit = limit,
            RikiSuperAdmin = rikiSuperAdmin?.ToLower() == "yes"
        };

        var result = await _mediator.Send(query, ct);
        return ToApiResponse(result);
    }
}

