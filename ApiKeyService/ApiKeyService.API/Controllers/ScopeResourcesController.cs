using ApiKeyService.Application.Commands.ScopeResource;
using ApiKeyService.Application.Models.Scope;
using ApiKeyService.Application.Queries.ScopeResource;
using Datum.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiKeyService.API.Controllers;

[Route("api/v1/scope-resources")]
[Authorize(Policy = "AdminOnly")]
public sealed class ScopeResourcesController : DatumControllerBase
{
    private readonly IMediator _mediator;

    public ScopeResourcesController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateScopeResourceRequestModel request, CancellationToken ct)
    {
        var command = new CreateScopeResourceCommand(
            request.Code,
            request.Name,
            request.Description,
            request.DisplayOrder);
        var result = await _mediator.Send(command, ct);
        return ToApiCreatedResponse(result, nameof(GetById), new { id = result.Value }, successMessage: "Scope resource created successfully");
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<List<ScopeResourceResponseModel>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll([FromQuery] bool activeOnly = false, CancellationToken ct = default)
    {
        var query = new GetScopeResourcesQuery(activeOnly);
        return ToApiResponse(await _mediator.Send(query, ct));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse<ScopeResourceResponseModel>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var query = new GetScopeResourceByIdQuery(id);
        return ToApiResponse(await _mediator.Send(query, ct));
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateScopeResourceRequestModel request, CancellationToken ct)
    {
        var command = new UpdateScopeResourceCommand(
            id,
            request.Name,
            request.Description,
            request.DisplayOrder);
        var result = await _mediator.Send(command, ct);
        if (!result.IsSuccess)
        {
            return ToApiResponse(result);
        }
        return ApiOk("Scope resource updated successfully");
    }
}
