using ContentService.Application.Models;
using Datum.Shared.Api;
using MediatR;

namespace ContentService.Application.Queries.Insights;

/// <summary>
/// Query to check user's access to insight pages.
/// </summary>
public class CheckInsightPageAccessQuery : IRequest<Result<InsightPageAccessResponseModel>>
{
    public int ConfigurationId { get; set; }
    public int? UserId { get; set; }
    public string? Email { get; set; }
    public int? IndustryRoleId { get; set; }
    public bool IsRequest { get; set; }
}
