using ContentService.Application.Models;
using Datum.Shared.Api;
using MediatR;

namespace ContentService.Application.Queries.Insights;

/// <summary>
/// Query to get insight preview (draft status).
/// </summary>
public class GetPreviewInsightQuery : IRequest<Result<InsightDetailModel>>
{
    public string? HashId { get; set; }
    public int ConfigurationId { get; set; }
}
