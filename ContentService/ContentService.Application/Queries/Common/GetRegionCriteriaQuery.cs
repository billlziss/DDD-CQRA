using ContentService.Application.Models;
using Datum.Shared.Api;
using MediatR;

namespace ContentService.Application.Queries.Common;

/// <summary>
/// Query to get acquisition criteria types with subtypes filtered by region.
/// Used for the getStateCityBaseOnPrefferedRegion endpoint.
/// </summary>
public class GetRegionCriteriaQuery : IRequest<Result<RegionCriteriaResponseModel>>
{
    public List<int>? RegionIds { get; set; }
}
