using ContentService.Application.Models;
using Datum.Shared.Api;
using MediatR;

namespace ContentService.Application.Queries.Insights;

/// <summary>
/// Query to get featured insights for a configuration.
/// </summary>
public class GetFeaturedInsightsQuery : IRequest<Result<IEnumerable<InsightListingItemModel>>>
{
    public int ConfigurationId { get; set; }
}
