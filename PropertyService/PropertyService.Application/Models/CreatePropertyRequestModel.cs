namespace PropertyService.Application.Models;

/// <summary>
/// Request model for creating a property.
/// </summary>
public class CreatePropertyRequestModel
{
    public string Name { get; set; } = string.Empty;
    public string? Title { get; set; }
    public string? MetaDescription { get; set; }
    public int CreatedBy { get; set; }
    public int? ConfigurationId { get; set; }
}

