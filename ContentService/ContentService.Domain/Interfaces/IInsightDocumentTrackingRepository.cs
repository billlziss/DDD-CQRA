using ContentService.Domain.Entities;

namespace ContentService.Domain.Interfaces;

/// <summary>
/// Repository interface for InsightDocumentTracking entities.
/// </summary>
public interface IInsightDocumentTrackingRepository
{
    Task<InsightDocumentTracking> AddAsync(InsightDocumentTracking tracking, CancellationToken ct = default);
}
