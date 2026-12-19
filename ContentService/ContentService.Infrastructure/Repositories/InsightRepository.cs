using ContentService.Domain.Entities;
using ContentService.Domain.Interfaces;
using ContentService.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace ContentService.Infrastructure.Repositories;

public class InsightRepository : IInsightRepository
{
    private readonly ContentServiceDbContext _context;

    public InsightRepository(ContentServiceDbContext context)
    {
        _context = context;
    }

    public async Task<Insight?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        return await _context.Insights
            .Include(i => i.Images)
            .Include(i => i.Elements).ThenInclude(e => e.ElementType)
            .Include(i => i.Tags)
            .FirstOrDefaultAsync(i => i.Id == id, ct);
    }

    public async Task<Insight?> GetByHashIdAsync(int hashId, CancellationToken ct = default)
    {
        return await _context.Insights
            .Include(i => i.Images)
            .Include(i => i.Elements).ThenInclude(e => e.ElementType)
            .Include(i => i.Tags)
            .FirstOrDefaultAsync(i => i.HashId == hashId.ToString() && !i.IsDeleted && i.SaveStatusId == 2, ct);
    }

    public async Task<Insight?> GetByUrlSlugAsync(string urlSlug, CancellationToken ct = default)
    {
        return await _context.Insights
            .Include(i => i.Images)
            .Include(i => i.Elements).ThenInclude(e => e.ElementType)
            .Include(i => i.Tags)
            .FirstOrDefaultAsync(i => i.UrlSlug == urlSlug && i.PostStatus == "Active", ct);
    }

    public async Task<(IEnumerable<Insight> Items, int TotalCount)> GetListingAsync(
        int configurationId,
        string? category,
        int page,
        int pageSize,
        CancellationToken ct = default)
    {
        var query = _context.Insights
            .Include(i => i.Images)
            .Include(i => i.Tags)
            .Include(i => i.Mappings)
            .Where(i => !i.IsDeleted && i.PostDate <= DateTime.UtcNow)
            .Where(i =>
                (i.ConfigurationId == configurationId && i.SaveStatusId == 2) ||
                i.Mappings.Any(m => m.ConfigurationId == configurationId && m.SaveStatusId == 2 && (m.ModifiedByHost == false || m.ModifiedByHost == null))
            );

        if (!string.IsNullOrEmpty(category))
        {
            query = query.Where(i => i.Category == category);
        }

        var totalCount = await query.CountAsync(ct);

        var items = await query
            .OrderByDescending(i => i.PublishedDate)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(ct);

        return (items, totalCount);
    }

    public async Task<IEnumerable<string>> GetCategoriesAsync(int configurationId, CancellationToken ct = default)
    {
        return await _context.Insights
            .Include(i => i.Mappings)
            .Where(i => !i.IsDeleted && i.PostStatus == "Active" && i.PostDate <= DateTime.UtcNow)
            .Where(i => i.Category != null && i.Category != "" && i.Category != "Featured")
            .Where(i =>
                (i.ConfigurationId == configurationId && i.SaveStatusId == 2) ||
                i.Mappings.Any(m => m.ConfigurationId == configurationId && m.SaveStatusId == 2 && m.ModifiedByHost == false)
            )
            .Select(i => i.Category!)
            .Distinct()
            .OrderByDescending(c => c)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<Insight>> GetRelatedInsightsAsync(
        int configurationId,
        string category,
        int excludeInsightId,
        CancellationToken ct = default)
    {
        return await _context.Insights
            .Include(i => i.Images)
            .Include(i => i.Tags)
            .Include(i => i.Mappings)
            .Where(i => !i.IsDeleted && i.PostStatus == "Active" && i.PostDate <= DateTime.UtcNow)
            .Where(i => i.Category == category && i.HashId != excludeInsightId.ToString())
            .Where(i =>
                (i.SaveStatusId == 2) ||
                i.Mappings.Any(m => m.SaveStatusId == 2 && (m.ModifiedByHost == false || m.ModifiedByHost == null))
            )
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<Insight>> GetFeaturedInsightsAsync(int configurationId, CancellationToken ct = default)
    {
        return await _context.FeaturedInsights
            .Include(f => f.Insight).ThenInclude(i => i!.Images)
            .Include(f => f.Insight).ThenInclude(i => i!.Tags)
            .Include(f => f.Insight).ThenInclude(i => i!.Mappings)
            .Where(f => f.ConfigurationId == configurationId && f.DisplayOrder != 0)
            .Where(f => f.Insight != null && !f.Insight.IsDeleted && f.Insight.PostDate <= DateTime.UtcNow)
            .Where(f =>
                (f.Insight!.ConfigurationId == configurationId && f.Insight.SaveStatusId == 2) ||
                f.Insight.Mappings.Any(m => m.ConfigurationId == configurationId && m.SaveStatusId == 2 && (m.ModifiedByHost == false || m.ModifiedByHost == null))
            )
            .OrderBy(f => f.DisplayOrder)
            .Select(f => f.Insight!)
            .ToListAsync(ct);
    }

    public async Task<Insight?> GetPreviewAsync(int hashId, CancellationToken ct = default)
    {
        return await _context.Insights
            .Include(i => i.Images)
            .Include(i => i.Elements).ThenInclude(e => e.ElementType)
            .Include(i => i.Tags)
            .FirstOrDefaultAsync(i => i.HashId == hashId.ToString() && i.PostStatus == "Draft", ct);
    }

    public async Task<Insight> AddAsync(Insight insight, CancellationToken ct = default)
    {
        await _context.Insights.AddAsync(insight, ct);
        await _context.SaveChangesAsync(ct);
        return insight;
    }

    public async Task UpdateAsync(Insight insight, CancellationToken ct = default)
    {
        _context.Insights.Update(insight);
        await _context.SaveChangesAsync(ct);
    }
}
