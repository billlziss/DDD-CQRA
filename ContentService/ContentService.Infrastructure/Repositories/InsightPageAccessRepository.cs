using ContentService.Domain.Entities;
using ContentService.Domain.Interfaces;
using ContentService.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace ContentService.Infrastructure.Repositories;

public class InsightPageAccessRepository : IInsightPageAccessRepository
{
    private readonly ContentServiceDbContext _context;

    public InsightPageAccessRepository(ContentServiceDbContext context)
    {
        _context = context;
    }

    public async Task<InsightPageAccess?> GetByUserIdAsync(int userId, int configurationId, CancellationToken ct = default)
    {
        return await _context.InsightPageAccess
            .FirstOrDefaultAsync(a => a.UserId == userId && a.ConfigurationId == configurationId, ct);
    }

    public async Task<InsightPageAccess?> GetByIndustryRoleAsync(int industryRoleId, int configurationId, CancellationToken ct = default)
    {
        return await _context.InsightPageAccess
            .FirstOrDefaultAsync(a => a.IndustryRoleId == industryRoleId && a.ConfigurationId == configurationId, ct);
    }

    public async Task<IEnumerable<InsightPageAccess>> GetDefaultAccessByConfigurationAsync(int configurationId, CancellationToken ct = default)
    {
        return await _context.InsightPageAccess
            .Where(a => a.HasDefaultAccess == true && a.ConfigurationId == configurationId)
            .Where(a => a.IndustryRoleId == 1 || a.IndustryRoleId == 2 || a.IndustryRoleId == 3)
            .ToListAsync(ct);
    }

    public async Task<InsightPageAccess> AddAsync(InsightPageAccess access, CancellationToken ct = default)
    {
        await _context.InsightPageAccess.AddAsync(access, ct);
        await _context.SaveChangesAsync(ct);
        return access;
    }

    public async Task UpdateAsync(InsightPageAccess access, CancellationToken ct = default)
    {
        _context.InsightPageAccess.Update(access);
        await _context.SaveChangesAsync(ct);
    }
}
