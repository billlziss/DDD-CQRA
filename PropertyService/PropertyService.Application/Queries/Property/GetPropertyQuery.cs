using Datum.Shared.Api;
using MediatR;
using PropertyService.Application.Models;

namespace PropertyService.Application.Queries.Property;

/// <summary>
/// Query to get a property by ID or hash ID.
/// </summary>
public class GetPropertyQuery : IRequest<Result<PropertyResponseModel>>
{
    public int? PropertyId { get; set; }
    public string? HashId { get; set; }
    public string? UrlSlug { get; set; }
}

