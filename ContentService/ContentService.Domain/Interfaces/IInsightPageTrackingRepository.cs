using ContentService.Domain.Entities;

namespace ContentService.Domain.Interfaces;

/// <summary>
/// Repository interface for InsightPageTracking entities.
/// </summary>
public interface IInsightPageTrackingRepository
{
    Task<InsightPageTracking> AddAsync(InsightPageTracking tracking, CancellationToken ct = default);
}
