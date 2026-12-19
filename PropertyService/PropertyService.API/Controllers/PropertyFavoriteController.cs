using PropertyService.Application.Commands.Property;
using PropertyService.Application.Queries.Property;
using Datum.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PropertyService.API.Controllers;

/// <summary>
/// Controller for property favorite operations.
/// </summary>
[ApiController]
[Route("api/v1/properties")]
public class PropertyFavoriteController : DatumControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<PropertyFavoriteController> _logger;

    public PropertyFavoriteController(IMediator mediator, ILogger<PropertyFavoriteController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Add/remove a property to/from user favorites (datum_child_api: POST /v1/favorite).
    /// Public endpoint (APIToken middleware equivalent).
    /// </summary>
    [HttpPost("favorite")] // Matches POST /v1/favorite
    [HttpPost("{id:int}/favorite")] // Alternative route
    [AllowAnonymous] // Public like datum_child_api (APIToken middleware, not auth:api)
    public async Task<IActionResult> Favorite([FromBody] FavoriteRequestModel request, CancellationToken ct)
    {
        if (!request.UserId.HasValue)
        {
            return BadRequest("User ID is required");
        }

        if (request.Action == "add" || request.Action == null)
        {
            var command = new AddFavoriteCommand
            {
                PropertyId = request.PropertyId,
                UserId = request.UserId.Value
            };
            var result = await _mediator.Send(command, ct);
            return ToApiResponse(result);
        }
        else
        {
            var command = new RemoveFavoriteCommand
            {
                PropertyId = request.PropertyId,
                UserId = request.UserId.Value
            };
            var result = await _mediator.Send(command, ct);
            return ToApiResponse(result);
        }
    }

    /// <summary>
    /// Get user's favorite properties (datum_child_api: POST /v1/get-favorite-property).
    /// Requires authentication.
    /// </summary>
    [HttpPost("get-favorite-property")] // Matches POST /v1/get-favorite-property
    [Authorize]
    public async Task<IActionResult> GetFavorites([FromBody] GetFavoritePropertyRequestModel? request, CancellationToken ct = default)
    {
        if (request == null || !request.UserId.HasValue)
        {
            return BadRequest("User ID is required");
        }

        var query = new GetFavoritePropertiesQuery
        {
            UserId = request.UserId.Value,
            PageNumber = request.PageNumber,
            PageSize = request.PageSize
        };

        var result = await _mediator.Send(query, ct);
        return ToApiResponse(result);
    }
}

/// <summary>
/// Request model for favorite operations (datum_child_api pattern).
/// </summary>
public class FavoriteRequestModel
{
    public int PropertyId { get; set; }
    public int? UserId { get; set; }
    public string? Action { get; set; } // "add" or "remove"
}

/// <summary>
/// Request model for getting favorite properties (datum_child_api pattern).
/// </summary>
public class GetFavoritePropertyRequestModel
{
    public int? UserId { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

