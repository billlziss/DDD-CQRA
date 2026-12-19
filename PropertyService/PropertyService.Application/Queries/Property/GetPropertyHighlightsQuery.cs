using Datum.Shared.Api;
using MediatR;
using PropertyService.Application.Models;

namespace PropertyService.Application.Queries.Property;

/// <summary>
/// Query to get property highlights for a property.
/// Matches datum_child_api: POST /v1/Highlights
/// </summary>
public class GetPropertyHighlightsQuery : IRequest<Result<List<PropertyHighlightResponseModel>>>
{
    public int PropertyId { get; set; }
    public int? PropertyType { get; set; } // 1 for Lease, 2 for Sale (optional)
}

/// <summary>
/// Response model for property highlights.
/// </summary>
public class PropertyHighlightResponseModel
{
    public string Name { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public string Label { get; set; } = string.Empty;
    public string Field { get; set; } = string.Empty;
    public string Class { get; set; } = string.Empty;
}

