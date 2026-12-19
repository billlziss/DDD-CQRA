using ContentService.Domain.Entities;
using ContentService.Domain.Interfaces;
using ContentService.Infrastructure.Context;

namespace ContentService.Infrastructure.Repositories;

public class InsightPageTrackingRepository : IInsightPageTrackingRepository
{
    private readonly ContentServiceDbContext _context;

    public InsightPageTrackingRepository(ContentServiceDbContext context)
    {
        _context = context;
    }

    public async Task<InsightPageTracking> AddAsync(InsightPageTracking tracking, CancellationToken ct = default)
    {
        await _context.InsightPageTrackings.AddAsync(tracking, ct);
        await _context.SaveChangesAsync(ct);
        return tracking;
    }
}
