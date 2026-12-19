using PropertyService.Domain.Entities;
using PropertyService.Domain.Interfaces;
using PropertyService.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace PropertyService.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for PropertyPageView entity.
/// </summary>
public class PropertyPageViewRepository : IPropertyPageViewRepository
{
    private readonly PropertyServiceDbContext _context;

    public PropertyPageViewRepository(PropertyServiceDbContext context)
    {
        _context = context;
    }

    public async Task AddAsync(PropertyPageView pageView, CancellationToken ct = default)
    {
        _context.PropertyPageViews.Add(pageView);
        await _context.SaveChangesAsync(ct);
    }

    public async Task<int> GetViewCountByPropertyIdAsync(int propertyId, CancellationToken ct = default)
    {
        return await _context.PropertyPageViews
            .CountAsync(x => x.PropertyId == propertyId, ct);
    }

    public async Task<IEnumerable<PropertyPageView>> GetByPropertyIdAsync(
        int propertyId,
        DateTime? fromDate = null,
        DateTime? toDate = null,
        CancellationToken ct = default)
    {
        var query = _context.PropertyPageViews.Where(x => x.PropertyId == propertyId);

        if (fromDate.HasValue)
            query = query.Where(x => x.CreatedAt >= fromDate.Value);

        if (toDate.HasValue)
            query = query.Where(x => x.CreatedAt <= toDate.Value);

        return await query.OrderByDescending(x => x.CreatedAt).ToListAsync(ct);
    }
}
