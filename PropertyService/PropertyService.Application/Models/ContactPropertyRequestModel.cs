namespace PropertyService.Application.Models;

/// <summary>
/// Request model for contacting property agents.
/// Matches datum_child_api POST /v1/contact-property.
/// </summary>
public class ContactPropertyRequestModel
{
    public int? PropertyId { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public int? UserId { get; set; } // Optional user context
}
