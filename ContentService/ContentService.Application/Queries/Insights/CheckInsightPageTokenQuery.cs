using ContentService.Application.Models;
using Datum.Shared.Api;
using MediatR;

namespace ContentService.Application.Queries.Insights;

/// <summary>
/// Query to verify insight page access token.
/// </summary>
public class CheckInsightPageTokenQuery : IRequest<Result<CheckInsightPageResponseModel>>
{
    public string? Token { get; set; }
    public int? CurrentUserId { get; set; }
}
