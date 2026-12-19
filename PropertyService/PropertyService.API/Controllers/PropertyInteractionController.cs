using PropertyService.Application.Commands.Property;
using PropertyService.Application.Models;
using Datum.Shared.Api;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace PropertyService.API.Controllers;

/// <summary>
/// Controller for property interaction operations (share, contact, view).
/// </summary>
[ApiController]
[Route("api/v1/properties")]
public class PropertyInteractionController : DatumControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<PropertyInteractionController> _logger;

    public PropertyInteractionController(IMediator mediator, ILogger<PropertyInteractionController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Share a property via email (datum_child_api: POST /v1/share-property).
    /// Public endpoint (APIToken middleware equivalent).
    /// </summary>
    [HttpPost("share-property")]
    [AllowAnonymous]
    public async Task<IActionResult> ShareProperty([FromBody] SharePropertyRequestModel request, CancellationToken ct = default)
    {
        var propertyId = request.PropertyId ?? 0;
        if (propertyId == 0)
        {
            return BadRequest("Property ID is required");
        }

        var command = new SharePropertyCommand
        {
            PropertyId = propertyId,
            ShareEmails = request.ShareEmail,
            YourEmail = request.YourEmail,
            YourName = request.YourName,
            Subject = request.Subject,
            Message = request.Message,
            PropertyUrl = request.Url
        };

        var result = await _mediator.Send(command, ct);
        return ToApiResponse(result);
    }

    /// <summary>
    /// Contact property owner/agent (datum_child_api: POST /v1/contact-property).
    /// Public endpoint (APIToken middleware equivalent).
    /// </summary>
    [HttpPost("contact-property")]
    [AllowAnonymous]
    public async Task<IActionResult> ContactProperty([FromBody] ContactPropertyRequestModel request, CancellationToken ct = default)
    {
        var propertyId = request.PropertyId ?? 0;
        if (propertyId == 0)
        {
            return BadRequest("Property ID is required");
        }

        var command = new ContactPropertyCommand
        {
            PropertyId = propertyId,
            Subject = request.Subject,
            Message = request.Message,
            UserId = request.UserId
        };

        var result = await _mediator.Send(command, ct);
        return ToApiResponse(result);
    }

    /// <summary>
    /// Record a property page view (datum_child_api: POST /v1/page-view).
    /// Public endpoint (APIToken middleware equivalent).
    /// </summary>
    [HttpPost("page-view")]
    [AllowAnonymous]
    public async Task<IActionResult> RecordPageView([FromBody] RecordPageViewRequestModel? request, CancellationToken ct = default)
    {
        var propertyId = request?.PropertyId ?? 0;
        if (propertyId == 0)
        {
            return BadRequest("Property ID is required");
        }

        var command = new RecordPageViewCommand
        {
            PropertyId = propertyId,
            UserId = request?.UserId,
            UserIpAddress = request?.UserIpAddress ?? HttpContext.Connection.RemoteIpAddress?.ToString()
        };

        var result = await _mediator.Send(command, ct);
        return ToApiResponse(result);
    }

    /// <summary>
    /// Submit a property inquiry request (datum_child_api: POST /v1/request-inquire).
    /// Sends detailed inquiry information to property agents.
    /// Public endpoint (APIToken middleware equivalent).
    /// </summary>
    [HttpPost("request-inquire")]
    [AllowAnonymous]
    public async Task<IActionResult> RequestInquire([FromBody] RequestInquireRequestModel request, CancellationToken ct = default)
    {
        if (request.PropertyId == 0)
        {
            return BadRequest("Property ID is required");
        }

        var command = new RequestInquireCommand
        {
            PropertyId = request.PropertyId,
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            WorkPhone = request.WorkPhone,
            Message = request.Message
        };

        var result = await _mediator.Send(command, ct);
        
        // Match datum_child_api response format
        if (result.IsSuccess)
        {
            return Ok(new
            {
                status = "success",
                message = "<h3>Thank you for your inquiry. <br/>A member of our team will be in touch shortly.</h3>",
                errors = new string[] { },
                data = new { }
            });
        }

        return ToApiResponse(result);
    }

    /// <summary>
    /// Share property tour request with agents (datum_child_api: POST /v1/tour-sharing).
    /// Public endpoint (APIToken middleware equivalent).
    /// </summary>
    [HttpPost("tour-sharing")]
    [AllowAnonymous]
    public async Task<IActionResult> TourSharingProperty([FromBody] TourSharingPropertyRequest request, CancellationToken ct = default)
    {
        var userId = GetUserIdFromClaims();

        var command = new TourSharingPropertyCommand
        {
            PropertyId = request.PropertyId,
            Message = request.Message,
            YourName = request.YourName,
            YourEmail = request.YourEmail,
            UserId = userId,
            UserIpAddress = HttpContext.Connection.RemoteIpAddress?.ToString(),
            ConfigurationId = GetConfigurationIdFromHeaders()
        };

        var result = await _mediator.Send(command, ct);
        
        // Match datum_child_api response format
        if (result.IsSuccess)
        {
            return Ok(new
            {
                status = "success",
                message = result.Value!.Message,
                errors = new string[] { },
                data = new { }
            });
        }

        return ToApiResponse(result);
    }

    private int? GetUserIdFromClaims()
    {
        var userIdClaim = User.FindFirst("sub")?.Value 
            ?? User.FindFirst("userId")?.Value
            ?? User.FindFirst("id")?.Value;
        
        if (!string.IsNullOrEmpty(userIdClaim) && int.TryParse(userIdClaim, out var userId))
        {
            return userId;
        }
        return null;
    }

    private int GetConfigurationIdFromHeaders()
    {
        if (HttpContext.Request.Headers.TryGetValue("ConfigurationId", out var configIdHeader) &&
            int.TryParse(configIdHeader.FirstOrDefault(), out var configId))
        {
            return configId;
        }
        return 0;
    }
}

/// <summary>
/// Request model for tour sharing property.
/// </summary>
public class TourSharingPropertyRequest
{
    public int PropertyId { get; set; }
    public string Message { get; set; } = string.Empty;
    public string? YourName { get; set; }
    public string? YourEmail { get; set; }
}
