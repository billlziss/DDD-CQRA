using AuthService.Domain.Entities;
using AuthService.Domain.Interfaces;
using AuthService.Domain.ValueObjects;
using AuthService.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for tenant configuration operations.
/// </summary>
public class ConfigurationRepository : IConfigurationRepository
{
    private readonly AuthDbContext _context;

    public ConfigurationRepository(AuthDbContext context)
    {
        _context = context;
    }

    public async Task<Configuration?> GetByIdAsync(ConfigurationId configurationId, CancellationToken ct = default)
    {
        return await _context.Configurations
            .FirstOrDefaultAsync(c => c.Id == configurationId, ct);
    }

    public async Task<Configuration?> GetByActivationKeyAsync(string activationKey, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(activationKey))
            return null;

        var normalizedKey = Configuration.NormalizeActivationKey(activationKey);

        return await _context.Configurations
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
            .FirstOrDefaultAsync(c => c.SiteUrl == normalizedUrl, ct);
    }

    public async Task<Configuration?> GetByAssociatedUserIdAsync(int userId, CancellationToken ct = default)
    {
        return await _context.Configurations
            .FirstOrDefaultAsync(c => c.AssociatedUserId == userId, ct);
    }

    public async Task<List<Configuration>> GetAllActiveAsync(CancellationToken ct = default)
    {
        return await _context.Configurations
            .Where(c => c.Status == ConfigurationStatus.Active)
            .ToListAsync(ct);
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
        _context.Configurations.Update(configuration);
        await _context.SaveChangesAsync(ct);
    }

    public async Task DeactivateAsync(ConfigurationId configurationId, CancellationToken ct = default)
    {
        var configuration = await _context.Configurations
            .FirstOrDefaultAsync(c => c.Id == configurationId, ct);

        if (configuration != null)
        {
            configuration.Deactivate();
            // Note: SaveChangesAsync must be called by the service/handler after this method
        }
    }
}

