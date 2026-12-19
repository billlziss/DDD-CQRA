using ContentService.Domain.Entities;
using ContentService.Domain.Interfaces;
using ContentService.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace ContentService.Infrastructure.Repositories;

public class InsightsPageTrackHistoryRepository : IInsightsPageTrackHistoryRepository
{
    private readonly ContentServiceDbContext _context;

    public InsightsPageTrackHistoryRepository(ContentServiceDbContext context)
    {
        _context = context;
    }

    public async Task<InsightsPageTrackHistory?> GetByTokenAsync(string token, CancellationToken ct = default)
    {
        return await _context.InsightsPageTrackHistories
            .FirstOrDefaultAsync(h => h.Token == token && h.Status == 1, ct);
    }

    public async Task<InsightsPageTrackHistory> AddAsync(InsightsPageTrackHistory history, CancellationToken ct = default)
    {
        await _context.InsightsPageTrackHistories.AddAsync(history, ct);
        await _context.SaveChangesAsync(ct);
        return history;
    }

    public async Task UpdateAsync(InsightsPageTrackHistory history, CancellationToken ct = default)
    {
        _context.InsightsPageTrackHistories.Update(history);
        await _context.SaveChangesAsync(ct);
    }
}
