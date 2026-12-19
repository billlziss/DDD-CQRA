namespace PropertyService.Application.Models;

/// <summary>
/// Request model for searching properties.
/// </summary>
public class SearchPropertiesRequestModel
{
    public int? ConfigurationId { get; set; }
    public int? PropertyStatusId { get; set; }
    public int? EntityStatusId { get; set; }
    public bool? IsFeatured { get; set; }
    public int? PageNumber { get; set; }
    public int? PageSize { get; set; }
}

