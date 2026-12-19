using Datum.Shared.Api;
using MediatR;
using PropertyService.Application.Models;

namespace PropertyService.Application.Queries.Property;

/// <summary>
/// Query to get a property preview (limited data for preview purposes).
/// </summary>
public class GetPropertyPreviewQuery : IRequest<Result<PropertyResponseModel>>
{
    public int? PropertyId { get; set; }
    public string? HashId { get; set; }
}

