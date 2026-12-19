using Datum.Shared.Api;
using MediatR;

namespace ContentService.Application.Queries.Insights;

/// <summary>
/// Query to get available insight categories.
/// </summary>
public class GetInsightCategoriesQuery : IRequest<Result<IEnumerable<string>>>
{
    public int ConfigurationId { get; set; }
}
