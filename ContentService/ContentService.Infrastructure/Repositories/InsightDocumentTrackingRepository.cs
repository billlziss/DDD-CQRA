using ContentService.Domain.Entities;
using ContentService.Domain.Interfaces;
using ContentService.Infrastructure.Context;

namespace ContentService.Infrastructure.Repositories;

public class InsightDocumentTrackingRepository : IInsightDocumentTrackingRepository
{
    private readonly ContentServiceDbContext _context;

    public InsightDocumentTrackingRepository(ContentServiceDbContext context)
    {
        _context = context;
    }

    public async Task<InsightDocumentTracking> AddAsync(InsightDocumentTracking tracking, CancellationToken ct = default)
    {
        await _context.InsightDocumentTrackings.AddAsync(tracking, ct);
        await _context.SaveChangesAsync(ct);
        return tracking;
    }
}
