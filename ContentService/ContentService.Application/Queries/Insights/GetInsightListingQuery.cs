using ContentService.Application.Models;
using Datum.Shared.Api;
using MediatR;

namespace ContentService.Application.Queries.Insights;

/// <summary>
/// Query to get paginated insight listing.
/// </summary>
public class GetInsightListingQuery : IRequest<Result<InsightListingResponseModel>>
{
    public int ConfigurationId { get; set; }
    public string? Category { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 9;
}
