using ContentService.Application.Commands.ContactForm;
using Datum.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ContentService.API.Controllers;

/// <summary>
/// Controller for contact form operations.
/// Route: /api/v1/contact-form
/// </summary>
[ApiController]
[Route("api/v1/contact-form")]
public class ContactFormController : DatumControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<ContactFormController> _logger;

    public ContactFormController(IMediator mediator, ILogger<ContactFormController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Submit contact form (public-facing).
    /// Matches datum_child_api: POST /v1/contact-form
    /// </summary>
    [HttpPost("submit")]
    [HttpPost("")] // Matches POST /v1/contact-form
    [AllowAnonymous]
    public async Task<IActionResult> Submit(
        [FromBody] SubmitContactFormRequest request,
        CancellationToken ct = default)
    {
        // Get IP address
        var ipAddress = HttpContext.Connection.RemoteIpAddress?.ToString();
        if (HttpContext.Request.Headers.ContainsKey("X-Forwarded-For"))
        {
            ipAddress = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault();
        }

        // Get user agent
        var userAgent = HttpContext.Request.Headers["User-Agent"].FirstOrDefault();

        var command = new SubmitContactFormCommand
        {
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            Phone = request.Phone,
            Subject = request.Subject,
            Message = request.Message,
            FilePath = request.FilePath,
            FileName = request.FileName,
            FileMimeType = request.FileMimeType,
            IpAddress = ipAddress,
            UserAgent = userAgent,
            ConfigurationId = request.ConfigurationId
        };

        var result = await _mediator.Send(command, ct);

        if (result.IsSuccess)
        {
            return Ok(new
            {
                status = "success",
                message = result.Value?.Message ?? "A member of our team will be in touch shortly. Thank you for your interest.",
                data = new
                {
                    submission_id = result.Value?.SubmissionId
                }
            });
        }

        return StatusCode(500, new
        {
            status = "error",
            message = result.Error ?? "An error occurred while processing your submission. Please try again later.",
            errors = new { }
        });
    }
}

/// <summary>
/// Request model for contact form submission.
/// </summary>
public class SubmitContactFormRequest
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Subject { get; set; }
    public string? Message { get; set; }
    public string? FilePath { get; set; }
    public string? FileName { get; set; }
    public string? FileMimeType { get; set; }
    public int? ConfigurationId { get; set; }
}

