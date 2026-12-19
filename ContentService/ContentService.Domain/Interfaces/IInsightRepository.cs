using ContentService.Domain.Entities;

namespace ContentService.Domain.Interfaces;

/// <summary>
/// Repository interface for Insight entities.
/// </summary>
public interface IInsightRepository
{
    Task<Insight?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Insight?> GetByHashIdAsync(int hashId, CancellationToken ct = default);
    Task<Insight?> GetByUrlSlugAsync(string urlSlug, CancellationToken ct = default);
    Task<(IEnumerable<Insight> Items, int TotalCount)> GetListingAsync(
        int configurationId,
        string? category,
        int page,
        int pageSize,
        CancellationToken ct = default);
    Task<IEnumerable<string>> GetCategoriesAsync(int configurationId, CancellationToken ct = default);
    Task<IEnumerable<Insight>> GetRelatedInsightsAsync(
        int configurationId,
        string category,
        int excludeInsightId,
        CancellationToken ct = default);
    Task<IEnumerable<Insight>> GetFeaturedInsightsAsync(int configurationId, CancellationToken ct = default);
    Task<Insight?> GetPreviewAsync(int hashId, CancellationToken ct = default);
    Task<Insight> AddAsync(Insight insight, CancellationToken ct = default);
    Task UpdateAsync(Insight insight, CancellationToken ct = default);
}
