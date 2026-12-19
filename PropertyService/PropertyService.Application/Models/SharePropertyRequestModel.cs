namespace PropertyService.Application.Models;

/// <summary>
/// Request model for sharing a property via email.
/// Matches datum_child_api POST /v1/share-property.
/// </summary>
public class SharePropertyRequestModel
{
    public int? PropertyId { get; set; }
    public string ShareEmail { get; set; } = string.Empty; // share_email in datum_child_api
    public string YourEmail { get; set; } = string.Empty; // your_email in datum_child_api
    public string YourName { get; set; } = string.Empty; // your_name in datum_child_api
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? Url { get; set; } // Property URL for link in email
}
