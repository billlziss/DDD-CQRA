using PropertyService.Domain.Entities;
using PropertyService.Domain.Interfaces;
using PropertyService.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace PropertyService.Infrastructure.Repositories;

public class PropertyHighlightsRepository : IPropertyHighlightsRepository
{
    private readonly PropertyServiceDbContext _context;

    public PropertyHighlightsRepository(PropertyServiceDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<PropertyHighlights>> GetByPropertyIdAsync(int propertyId, CancellationToken ct = default)
    {
        return await _context.PropertyHighlights
            .Where(ph => ph.PropertyId == propertyId && ph.EntityStatusId == 1)
            .OrderBy(ph => ph.SortingOrder)
            .ToListAsync(ct);
    }
}

