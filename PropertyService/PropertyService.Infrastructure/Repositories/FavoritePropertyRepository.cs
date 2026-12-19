using PropertyService.Domain.Entities;
using PropertyService.Domain.Interfaces;
using PropertyService.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace PropertyService.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for FavoriteProperty entity.
/// </summary>
public class FavoritePropertyRepository : IFavoritePropertyRepository
{
    private readonly PropertyServiceDbContext _context;

    public FavoritePropertyRepository(PropertyServiceDbContext context)
    {
        _context = context;
    }

    public async Task<FavoriteProperty?> GetByUserAndPropertyAsync(int userId, int propertyId, CancellationToken ct = default)
    {
        return await _context.FavoriteProperties
            .FirstOrDefaultAsync(x => x.AdminId == userId && x.PropertyId == propertyId, ct);
    }

    public async Task<IEnumerable<FavoriteProperty>> GetByUserIdAsync(int userId, int? configurationId = null, CancellationToken ct = default)
    {
        var query = _context.FavoriteProperties
            .Where(x => x.AdminId == userId && x.Favorite);

        if (configurationId.HasValue)
            query = query.Where(x => x.ConfigurationId == configurationId.Value);

        return await query.ToListAsync(ct);
    }

    public async Task<IEnumerable<int>> GetFavoritePropertyIdsAsync(int userId, int? configurationId = null, CancellationToken ct = default)
    {
        var query = _context.FavoriteProperties
            .Where(x => x.AdminId == userId && x.Favorite);

        if (configurationId.HasValue)
            query = query.Where(x => x.ConfigurationId == configurationId.Value);

        return await query.Select(x => x.PropertyId).ToListAsync(ct);
    }

    public async Task<bool> IsFavoriteAsync(int userId, int propertyId, CancellationToken ct = default)
    {
        return await _context.FavoriteProperties
            .AnyAsync(x => x.AdminId == userId && x.PropertyId == propertyId && x.Favorite, ct);
    }

    public async Task AddAsync(FavoriteProperty favorite, CancellationToken ct = default)
    {
        _context.FavoriteProperties.Add(favorite);
        await _context.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(FavoriteProperty favorite, CancellationToken ct = default)
    {
        _context.FavoriteProperties.Update(favorite);
        await _context.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(FavoriteProperty favorite, CancellationToken ct = default)
    {
        _context.FavoriteProperties.Remove(favorite);
        await _context.SaveChangesAsync(ct);
    }

    public async Task<int> GetCountByUserIdAsync(int userId, int? configurationId = null, CancellationToken ct = default)
    {
        var query = _context.FavoriteProperties
            .Where(x => x.AdminId == userId && x.Favorite);

        if (configurationId.HasValue)
            query = query.Where(x => x.ConfigurationId == configurationId.Value);

        return await query.CountAsync(ct);
    }
}
