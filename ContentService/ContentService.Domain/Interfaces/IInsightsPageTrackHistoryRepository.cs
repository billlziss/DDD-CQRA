using ContentService.Domain.Entities;

namespace ContentService.Domain.Interfaces;

/// <summary>
/// Repository interface for InsightsPageTrackHistory entities.
/// </summary>
public interface IInsightsPageTrackHistoryRepository
{
    Task<InsightsPageTrackHistory?> GetByTokenAsync(string token, CancellationToken ct = default);
    Task<InsightsPageTrackHistory> AddAsync(InsightsPageTrackHistory history, CancellationToken ct = default);
    Task UpdateAsync(InsightsPageTrackHistory history, CancellationToken ct = default);
}
