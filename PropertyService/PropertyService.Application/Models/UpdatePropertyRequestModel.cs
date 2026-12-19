namespace PropertyService.Application.Models;

/// <summary>
/// Request model for updating a property.
/// </summary>
public class UpdatePropertyRequestModel
{
    public int? PropertyId { get; set; } // For admin controller (datum_api pattern)
    public string? Title { get; set; }
    public string? MetaDescription { get; set; }
    public string? PropertyContent { get; set; }
    public string? CDDescription { get; set; }
    public int? UpdatedBy { get; set; }
}

