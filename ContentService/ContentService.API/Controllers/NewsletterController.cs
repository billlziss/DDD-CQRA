using ContentService.Application.Commands.Newsletter;
using Datum.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ContentService.API.Controllers;

/// <summary>
/// Controller for newsletter subscription operations.
/// Route: /api/v1/newsletter
/// </summary>
[ApiController]
[Route("api/v1/newsletter")]
public class NewsletterController : DatumControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<NewsletterController> _logger;

    public NewsletterController(IMediator mediator, ILogger<NewsletterController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Subscribe to newsletter (public-facing).
    /// Matches datum_child_api: POST /v1/newsletter-subscribe
    /// </summary>
    [HttpPost("subscribe")]
    [HttpPost("newsletter-subscribe")] // Legacy route for compatibility
    [AllowAnonymous]
    public async Task<IActionResult> Subscribe(
        [FromBody] SubscribeNewsletterRequest request,
        [FromQuery] string? email_subscribe = null, // Legacy parameter name
        CancellationToken ct = default)
    {
        // Support both new format and legacy format
        var email = request.Email ?? email_subscribe ?? string.Empty;
        
        if (string.IsNullOrWhiteSpace(email))
        {
            return BadRequest(new
            {
                status = "error",
                message = "Invalid email address",
                errors = new { email_subscribe = new[] { "The email field is required." } }
            });
        }

        // Get user ID if authenticated
        int? userId = null;
        if (User.Identity?.IsAuthenticated == true)
        {
            var userIdClaim = User.FindFirst("UserId")?.Value;
            if (int.TryParse(userIdClaim, out var parsedUserId))
            {
                userId = parsedUserId;
            }
        }

        // Get IP address
        var requestIp = HttpContext.Connection.RemoteIpAddress?.ToString();
        if (HttpContext.Request.Headers.ContainsKey("X-Forwarded-For"))
        {
            requestIp = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault();
        }

        var command = new SubscribeNewsletterCommand
        {
            Email = email,
            UserId = userId,
            RequestIp = requestIp
        };

        var result = await _mediator.Send(command, ct);

        if (result.IsSuccess)
        {
            return Ok(new
            {
                status = "success",
                message = result.Value?.Message ?? "Thank you for subscribing!"
            });
        }

        return StatusCode(500, new
        {
            status = "error",
            message = result.Error ?? "An error occurred while processing your subscription. Please try again later."
        });
    }
}

/// <summary>
/// Request model for newsletter subscription.
/// </summary>
public class SubscribeNewsletterRequest
{
    public string? Email { get; set; }
}

