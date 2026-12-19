using PropertyService.Domain.Entities;
using PropertyService.Domain.Interfaces;
using PropertyService.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace PropertyService.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for DocumentVaultListingPageAccess entity.
/// </summary>
public class DocumentVaultListingPageAccessRepository : IDocumentVaultListingPageAccessRepository
{
    private readonly PropertyServiceDbContext _context;

    public DocumentVaultListingPageAccessRepository(PropertyServiceDbContext context)
    {
        _context = context;
    }

    public async Task<int?> GetPropertyPrivacyLevelAsync(int propertyId, CancellationToken ct = default)
    {
        var setting = await _context.PropertyListingSettings
            .FirstOrDefaultAsync(x => x.PropertyId == propertyId, ct);
        return setting?.PrivacyLevelId;
    }

    public async Task<bool> CheckAllIndustryRolesHaveDefaultAccessAsync(int propertyId, CancellationToken ct = default)
    {
        var industryRoleIds = new[] { 1, 2, 3 };

        var accessRecords = await _context.DocumentVaultListingPageAccesses
            .Where(x =>
                x.PropertyId == propertyId &&
                x.IndustryRoleId.HasValue &&
                industryRoleIds.Contains(x.IndustryRoleId.Value) &&
                x.HasDefaultAccess == true)
            .ToListAsync(ct);

        return accessRecords.Count == 3;
    }

    public async Task<DocumentVaultListingPageAccess?> GetByIndustryRoleAsync(
        int industryRoleId,
        int propertyId,
        CancellationToken ct = default)
    {
        return await _context.DocumentVaultListingPageAccesses
            .FirstOrDefaultAsync(x =>
                x.IndustryRoleId == industryRoleId &&
                x.PropertyId == propertyId,
                ct);
    }

    public async Task<DocumentVaultListingPageAccess?> GetByUserIdAsync(
        int userId,
        int propertyId,
        CancellationToken ct = default)
    {
        return await _context.DocumentVaultListingPageAccesses
            .FirstOrDefaultAsync(x =>
                x.UserId == userId &&
                x.PropertyId == propertyId,
                ct);
    }

    public async Task<DocumentVaultListingPageAccess?> GetByUserIdOrEmailAsync(
        int userId,
        string email,
        int propertyId,
        CancellationToken ct = default)
    {
        return await _context.DocumentVaultListingPageAccesses
            .FirstOrDefaultAsync(x =>
                x.PropertyId == propertyId &&
                (x.UserId == userId || x.UserEmail == email),
                ct);
    }

    public async Task<int> CreateOrUpdateAccessRequestAsync(
        int userId,
        int propertyId,
        int configurationId,
        int? existingId = null,
        CancellationToken ct = default)
    {
        if (existingId.HasValue)
        {
            var existing = await _context.DocumentVaultListingPageAccesses
                .FirstOrDefaultAsync(x => x.Id == existingId.Value, ct);
            if (existing != null)
            {
                existing.UpdateToRequested(userId, configurationId);
                await _context.SaveChangesAsync(ct);
                return existing.Id;
            }
        }

        var newAccess = DocumentVaultListingPageAccess.CreateAccessRequest(userId, propertyId, configurationId);
        _context.DocumentVaultListingPageAccesses.Add(newAccess);
        await _context.SaveChangesAsync(ct);
        return newAccess.Id;
    }
}
