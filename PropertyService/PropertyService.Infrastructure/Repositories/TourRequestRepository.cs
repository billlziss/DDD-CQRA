using PropertyService.Domain.Entities;
using PropertyService.Domain.Interfaces;
using PropertyService.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace PropertyService.Infrastructure.Repositories;

public class TourRequestRepository : ITourRequestRepository
{
    private readonly PropertyServiceDbContext _context;

    public TourRequestRepository(PropertyServiceDbContext context)
    {
        _context = context;
    }

    public async Task<TourRequest> AddAsync(TourRequest tourRequest, CancellationToken ct = default)
    {
        await _context.TourRequests.AddAsync(tourRequest, ct);
        await _context.SaveChangesAsync(ct);
        return tourRequest;
    }

    public async Task<IEnumerable<TourRequest>> GetByPropertyIdAsync(int propertyId, CancellationToken ct = default)
    {
        return await _context.TourRequests
            .Where(tr => tr.PropertyId == propertyId)
            .OrderByDescending(tr => tr.CreatedDate)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<TourRequest>> GetByUserIdAsync(int userId, CancellationToken ct = default)
    {
        return await _context.TourRequests
            .Where(tr => tr.UserId == userId)
            .OrderByDescending(tr => tr.CreatedDate)
            .ToListAsync(ct);
    }
}

