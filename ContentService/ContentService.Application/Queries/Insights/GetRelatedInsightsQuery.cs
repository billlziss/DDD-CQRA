using ContentService.Application.Models;
using Datum.Shared.Api;
using MediatR;

namespace ContentService.Application.Queries.Insights;

/// <summary>
/// Query to get related insights by category.
/// </summary>
public class GetRelatedInsightsQuery : IRequest<Result<IEnumerable<InsightListingItemModel>>>
{
    public int ConfigurationId { get; set; }
    public string? Category { get; set; }
    public int ExcludeInsightId { get; set; }
}
