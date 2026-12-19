namespace PropertyService.Application.Models;

/// <summary>
/// Request model for recording a page view.
/// </summary>
public class RecordPageViewRequestModel
{
    public int? PropertyId { get; set; } // For datum_child_api pattern (in body)
    public int? UserId { get; set; }
    public string? UserIpAddress { get; set; }
}

