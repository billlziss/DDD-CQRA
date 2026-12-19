using Datum.Shared.Api;
using Datum.Shared.Application;
using MediatR;
using PropertyService.Application.Models;

namespace PropertyService.Application.Queries.Property;

/// <summary>
/// Query to get featured property listings.
/// </summary>
public class GetFeaturedListingsQuery : IRequest<Result<List<PropertyResponseModel>>>
{
    public int? UserId { get; set; }
    public int? ConfigurationId { get; set; }
}

