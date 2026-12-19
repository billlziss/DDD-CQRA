using Datum.Shared.Api;
using Datum.Shared.Application;
using MediatR;
using PropertyService.Application.Models;

namespace PropertyService.Application.Queries.Property;

/// <summary>
/// Query to get user's favorite properties.
/// </summary>
public class GetFavoritePropertiesQuery : IRequest<Result<PagedResult<PropertyResponseModel>>>
{
    public int UserId { get; set; }
    public int? ConfigurationId { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

