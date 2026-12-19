using ContentService.Domain.Entities;

namespace ContentService.Domain.Interfaces;

/// <summary>
/// Repository interface for InsightPageAccess entities.
/// </summary>
public interface IInsightPageAccessRepository
{
    Task<InsightPageAccess?> GetByUserIdAsync(int userId, int configurationId, CancellationToken ct = default);
    Task<InsightPageAccess?> GetByIndustryRoleAsync(int industryRoleId, int configurationId, CancellationToken ct = default);
    Task<IEnumerable<InsightPageAccess>> GetDefaultAccessByConfigurationAsync(int configurationId, CancellationToken ct = default);
    Task<InsightPageAccess> AddAsync(InsightPageAccess access, CancellationToken ct = default);
    Task UpdateAsync(InsightPageAccess access, CancellationToken ct = default);
}
