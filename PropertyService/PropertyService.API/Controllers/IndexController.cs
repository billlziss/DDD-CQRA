using PropertyService.Application.Commands.Index;
using Datum.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PropertyService.API.Controllers;

/// <summary>
/// Controller for Azure AI Search indexing operations.
/// Corresponds to PropertyIndexController from datum_child_api.
/// Route: /api/v1/index
/// </summary>
[ApiController]
[Route("api/v1/index")]
public class IndexController : DatumControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<IndexController> _logger;

    public IndexController(IMediator mediator, ILogger<IndexController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Upload properties to Azure AI Search index.
    /// Corresponds to PropertyIndexController.upload from datum_child_api.
    /// </summary>
    [HttpPost("properties")]
    [AllowAnonymous] // Consider adding API key protection in production
    public async Task<IActionResult> UploadPropertiesToIndex(CancellationToken ct)
    {
        var command = new UploadPropertiesIndexCommand();
        var result = await _mediator.Send(command, ct);

        if (!result.IsSuccess)
        {
            return StatusCode(500, new { success = false, message = result.Error });
        }

        return Ok(new
        {
            success = result.Value!.Success,
            uploaded_records = result.Value.UploadedRecords,
            failed_records = result.Value.FailedRecords,
            sync_duration_seconds = result.Value.SyncDurationSeconds
        });
    }

    /// <summary>
    /// Upload users to Azure AI Search index.
    /// Corresponds to PropertyIndexController.uploadUsers from datum_child_api.
    /// </summary>
    [HttpPost("users")]
    [AllowAnonymous] // Consider adding API key protection in production
    public async Task<IActionResult> UploadUsersToIndex(CancellationToken ct)
    {
        var command = new UploadUsersIndexCommand();
        var result = await _mediator.Send(command, ct);

        if (!result.IsSuccess)
        {
            return StatusCode(500, new { success = false, message = result.Error });
        }

        return Ok(new
        {
            success = result.Value!.Success,
            uploaded_records = result.Value.UploadedRecords,
            failed_records = result.Value.FailedRecords,
            sync_duration_seconds = result.Value.SyncDurationSeconds
        });
    }
}
