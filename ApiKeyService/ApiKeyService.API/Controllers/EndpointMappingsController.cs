using ApiKeyService.Application.Commands;
using ApiKeyService.Application.Models.EndpointMapping;
using ApiKeyService.Application.Queries;
using Datum.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ApiKeyService.API.Controllers;

[Route("api/v1/endpoint-mappings")]
[Authorize(Policy = "AdminOnly")]
public sealed class EndpointMappingsController : DatumControllerBase
{
    private readonly IMediator _mediator;

    public EndpointMappingsController(IMediator mediator) => _mediator = mediator;

    [HttpPost]
    [ProducesResponseType(typeof(ApiResponse<int>), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Create([FromBody] CreateEndpointMappingRequestModel request, CancellationToken ct)
    {
        var command = new CreateEndpointMappingCommand(request.HttpMethod, request.Route, request.RequiredScopes);
        var result = await _mediator.Send(command, ct);
        return ToApiCreatedResponse(result, nameof(GetAll), successMessage: "Endpoint mapping created successfully");
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateEndpointMappingRequestModel request, CancellationToken ct)
    {
        var command = new UpdateEndpointMappingCommand(id, request.RequiredScopes);
        var result = await _mediator.Send(command, ct);
        if (!result.IsSuccess)
        {
            return ToApiResponse(result);
        }
        return ApiOk("Endpoint mapping updated successfully");
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ApiResponse), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var command = new DeleteEndpointMappingCommand(id);
        var result = await _mediator.Send(command, ct);
        return ToApiResponse(result, "Endpoint mapping deleted successfully");
    }

    [HttpGet]
    [ProducesResponseType(typeof(ApiResponse<List<EndpointMappingResponseModel>>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var query = new GetEndpointMappingsQuery();
        return ToApiResponse(await _mediator.Send(query, ct));
    }
}
