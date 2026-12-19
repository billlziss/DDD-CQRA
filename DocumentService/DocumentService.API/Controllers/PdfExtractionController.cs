using Datum.Shared.Api;
using DocumentService.Application.Commands.PdfExtraction;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DocumentService.API.Controllers;

/// <summary>
/// Controller for AI-powered PDF content extraction.
/// Corresponds to PdfAiScrapController from datum_child_api.
/// Route: /api/v1/pdf
/// </summary>
[ApiController]
[Route("api/v1/pdf")]
public class PdfExtractionController : DatumControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<PdfExtractionController> _logger;

    public PdfExtractionController(IMediator mediator, ILogger<PdfExtractionController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Extract property data from a PDF using AI.
    /// Corresponds to PdfAiScrapController.store2 from datum_child_api.
    /// </summary>
    [HttpPost("extract")]
    [AllowAnonymous]
    [RequestSizeLimit(50 * 1024 * 1024)] // 50MB limit
    public async Task<IActionResult> ExtractPropertyData(IFormFile file, CancellationToken ct)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest(new { status = "failed", message = "No file uploaded" });
        }

        if (!file.ContentType.Contains("pdf", StringComparison.OrdinalIgnoreCase) &&
            !file.FileName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest(new { status = "failed", message = "File must be a PDF" });
        }

        using var stream = file.OpenReadStream();
        var command = new ExtractPropertyDataCommand
        {
            PdfStream = stream,
            FileName = file.FileName
        };

        var result = await _mediator.Send(command, ct);

        if (!result.IsSuccess)
        {
            return Ok(new
            {
                status = "failed",
                message = result.Error,
                errors = Array.Empty<string>(),
                data = (object?)null
            });
        }

        return Ok(new
        {
            status = "success",
            message = string.Empty,
            errors = Array.Empty<string>(),
            data = result.Value
        });
    }
}
