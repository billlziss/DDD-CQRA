using PropertyService.Domain.Entities;
using PropertyService.Domain.Interfaces;
using PropertyService.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace PropertyService.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for ListingPageAccess entity.
/// </summary>
public class ListingPageAccessRepository : IListingPageAccessRepository
{
    private readonly PropertyServiceDbContext _context;

    public ListingPageAccessRepository(PropertyServiceDbContext context)
    {
        _context = context;
    }

    public async Task<ListingPageAccess?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await _context.ListingPageAccesses
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    public async Task<ListingPageAccess?> GetByIndustryRoleAsync(
        int industryRoleId,
        int configurationId,
        CancellationToken ct = default)
    {
        return await _context.ListingPageAccesses
            .FirstOrDefaultAsync(x =>
                x.IndustryRoleId == industryRoleId &&
                x.ConfigurationId == configurationId,
                ct);
    }

    public async Task<ListingPageAccess?> GetByUserIdAsync(
        int userId,
        int configurationId,
        CancellationToken ct = default)
    {
        return await _context.ListingPageAccesses
            .FirstOrDefaultAsync(x =>
                x.UserId == userId &&
                x.ConfigurationId == configurationId,
                ct);
    }

    public async Task<ListingPageAccess?> GetByUserIdOrEmailAsync(
        int userId,
        string email,
        int configurationId,
        CancellationToken ct = default)
    {
        return await _context.ListingPageAccesses
            .FirstOrDefaultAsync(x =>
                x.ConfigurationId == configurationId &&
                (x.UserId == userId || x.Email == email),
                ct);
    }

    public async Task<bool> CheckAllIndustryRolesHaveDefaultAccessAsync(
        int configurationId,
        CancellationToken ct = default)
    {
        // Check if industry roles 1, 2, and 3 all have default access
        var industryRoleIds = new[] { 1, 2, 3 };

        var accessRecords = await _context.ListingPageAccesses
            .Where(x =>
                x.ConfigurationId == configurationId &&
                x.IndustryRoleId.HasValue &&
                industryRoleIds.Contains(x.IndustryRoleId.Value))
            .ToListAsync(ct);

        // Check if all industry roles have records with HasDefaultAccess = true
        return industryRoleIds.All(roleId =>
            accessRecords.Any(a =>
                a.IndustryRoleId == roleId &&
                a.HasDefaultAccess == true));
    }

    public async Task<int> CreateOrUpdateAccessRequestAsync(
        int userId,
        int configurationId,
        int? existingId = null,
        CancellationToken ct = default)
    {
        if (existingId.HasValue)
        {
            var existing = await GetByIdAsync(existingId.Value, ct);
            if (existing != null)
            {
                existing.UpdateToRequested(userId, configurationId);
                await _context.SaveChangesAsync(ct);
                return existing.Id;
            }
        }

        // Create new access request
        var newAccess = ListingPageAccess.CreateAccessRequest(userId, configurationId);
        _context.ListingPageAccesses.Add(newAccess);
        await _context.SaveChangesAsync(ct);
        return newAccess.Id;
    }
}
