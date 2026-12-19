using ApiKeyService.Application.Commands;
using ApiKeyService.Application.Models.Scope;
using ApiKeyService.Application.Queries;
using Datum.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiKeyService.API.Controllers;

[Route("api/v1/scopes")]
[Authorize(Policy = "AdminOnly")]
public sealed class ScopesController : DatumControllerBase
{
    private readonly IMediator _mediator;

    public ScopesController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateScopeDefinitionRequestModel request, CancellationToken ct)
    {
        var command = new CreateScopeDefinitionCommand(request.ActionId, request.ResourceId, request.Description);
        var result = await _mediator.Send(command, ct);
        return ToApiCreatedResponse(result, nameof(GetAll), successMessage: "Scope created successfully");
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<List<ScopeDefinitionResponseModel>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var query = new GetScopesQuery();
        return ToApiResponse(await _mediator.Send(query, ct));
    }
}
