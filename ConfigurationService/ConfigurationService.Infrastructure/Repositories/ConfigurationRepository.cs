using ConfigurationService.Domain.Entities;
using ConfigurationService.Domain.Interfaces;
using ConfigurationService.Domain.ValueObjects;
using ConfigurationService.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace ConfigurationService.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for tenant configuration operations.
/// </summary>
public class ConfigurationRepository : IConfigurationRepository
{
    private readonly ConfigurationDbContext _context;

    public ConfigurationRepository(ConfigurationDbContext context)
    {
        _context = context;
    }

    public async Task<Configuration?> GetByIdAsync(ConfigurationId configurationId, CancellationToken ct = default)
    {
        return await _context.Configurations
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == configurationId, ct);
    }

    public async Task<Configuration?> GetByActivationKeyAsync(string activationKey, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(activationKey))
            return null;

        var normalizedKey = Configuration.NormalizeActivationKey(activationKey);

        return await _context.Configurations
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.ActivationKey == normalizedKey, ct);
    }

    public async Task<Configuration?> GetByActivationKeyAndSiteUrlAsync(string activationKey, string siteUrl, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(activationKey) || string.IsNullOrWhiteSpace(siteUrl))
            return null;

        var normalizedKey = Configuration.NormalizeActivationKey(activationKey);
        var normalizedUrl = Configuration.NormalizeSiteUrl(siteUrl);

        // Note: Status validation is handled by the service layer via configuration.CanBeUsed
        return await _context.Configurations
            .AsNoTracking()
            .FirstOrDefaultAsync(c =>
                c.ActivationKey == normalizedKey &&
                c.SiteUrl == normalizedUrl, ct);
    }

    public async Task<Configuration?> GetBySiteUrlAsync(string siteUrl, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(siteUrl))
            return null;

        var normalizedUrl = Configuration.NormalizeSiteUrl(siteUrl);

        return await _context.Configurations
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.SiteUrl == normalizedUrl, ct);
    }

    public async Task<Configuration?> GetByAssociatedUserIdAsync(int userId, CancellationToken ct = default)
    {
        return await _context.Configurations
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.AssociatedUserId == userId, ct);
    }

    public async Task<List<Configuration>> GetAllActiveAsync(CancellationToken ct = default)
    {
        return await _context.Configurations
            .AsNoTracking()
            .Where(c => c.Status == ConfigurationStatus.Active)
            .ToListAsync(ct);
    }

    public async Task<bool> IsUsableAsync(string activationKey, string siteUrl, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(activationKey) || string.IsNullOrWhiteSpace(siteUrl))
            return false;

        var normalizedKey = Configuration.NormalizeActivationKey(activationKey);
        var normalizedUrl = Configuration.NormalizeSiteUrl(siteUrl);
        var now = DateTime.UtcNow;

        return await _context.Configurations
            .AsNoTracking()
            .AnyAsync(c =>
                c.ActivationKey == normalizedKey &&
                c.SiteUrl == normalizedUrl &&
                c.Status == ConfigurationStatus.Active &&
                (c.ExpiredDate == null || c.ExpiredDate > now), ct);
    }

    public async Task<bool> IsUsableAsync(ConfigurationId configurationId, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;

        return await _context.Configurations
            .AsNoTracking()
            .AnyAsync(c =>
                c.Id == configurationId &&
                c.Status == ConfigurationStatus.Active &&
                (c.ExpiredDate == null || c.ExpiredDate > now), ct);
    }

    public async Task<bool> ActivationKeyExistsAsync(string activationKey, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(activationKey))
            return false;

        var normalizedKey = Configuration.NormalizeActivationKey(activationKey);

        return await _context.Configurations
            .AnyAsync(c => c.ActivationKey == normalizedKey, ct);
    }

    public async Task<bool> SiteUrlExistsAsync(string siteUrl, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(siteUrl))
            return false;

        var normalizedUrl = Configuration.NormalizeSiteUrl(siteUrl);

        return await _context.Configurations
            .AnyAsync(c => c.SiteUrl == normalizedUrl, ct);
    }

    public async Task<Configuration> InsertAsync(Configuration configuration, CancellationToken ct = default)
    {
        await _context.Configurations.AddAsync(configuration, ct);
        return configuration;
    }

    public async Task UpdateAsync(Configuration configuration, CancellationToken ct = default)
    {
        // All read methods use AsNoTracking(), so entities arriving here are detached.
        // Update() reattaches and marks all columns modified — correct for detached entities.
        _context.Configurations.Update(configuration);
        await _context.SaveChangesAsync(ct);
    }

    public async Task DeactivateAsync(ConfigurationId configurationId, CancellationToken ct = default)
    {
        // ExecuteUpdateAsync issues a single UPDATE without loading the entity.
        // This fixes the previous two-round-trip pattern (SELECT then SaveChanges by caller)
        // and eliminates the latent bug where callers had to remember to call SaveChangesAsync.
        // NOTE: the calling handler is responsible for evicting the relevant cache entries
        // (ByCombo, ByActivationKey, ById) after calling this method.
        await _context.Configurations
            .Where(c => c.Id == configurationId)
            .ExecuteUpdateAsync(s => s
                .SetProperty(c => c.Status, ConfigurationStatus.Inactive)
                .SetProperty(c => c.UpdatedAt, (DateTime?)DateTime.UtcNow), ct);
    }
}
