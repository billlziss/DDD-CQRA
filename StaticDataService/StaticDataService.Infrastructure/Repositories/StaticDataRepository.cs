using Microsoft.EntityFrameworkCore;
using StaticDataService.Domain.Entities;
using StaticDataService.Domain.Interfaces;
using StaticDataService.Infrastructure.Context;

namespace StaticDataService.Infrastructure.Repositories;

public class StaticDataRepository : IStaticDataRepository
{
    private readonly IDbContextFactory<StaticDataDbContext> _contextFactory;

    public StaticDataRepository(IDbContextFactory<StaticDataDbContext> contextFactory)
    {
        _contextFactory = contextFactory;
    }

    public async Task<IEnumerable<ExchangeStatus>> GetExchangeStatusesAsync(CancellationToken ct = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        return await context.ExchangeStatuses
            .AsNoTracking()
            .Where(x => x.Active)
            .OrderBy(x => x.ExchangeStatusName)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<IndustryRole>> GetIndustryRolesAsync(CancellationToken ct = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        return await context.IndustryRoles
            .AsNoTracking()
            .Where(x => x.Active)
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.Role)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<BrokerType>> GetBrokerTypesAsync(CancellationToken ct = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        return await context.BrokerTypes
            .AsNoTracking()
            .Where(x => x.Active && !x.IsAdminType)
            .OrderBy(x => x.Type)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<InvestorType>> GetInvestorTypesAsync(CancellationToken ct = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        return await context.InvestorTypes
            .AsNoTracking()
            .Where(x => x.Active)
            .OrderBy(x => x.Type)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<SpaceNeeds>> GetSpaceNeedsAsync(CancellationToken ct = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        return await context.SpaceNeeds
            .AsNoTracking()
            .Where(x => x.Active)
            .OrderBy(x => x.Order)
            .ThenBy(x => x.Name)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<Country>> GetCountriesAsync(CancellationToken ct = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        return await context.Countries
            .AsNoTracking()
            .OrderBy(x => x.CountryName)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<State>> GetStatesAsync(CancellationToken ct = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        return await context.States
            .AsNoTracking()
            .OrderBy(x => x.StateName)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<Company>> GetCompaniesAsync(CancellationToken ct = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        return await context.Companies
            .AsNoTracking()
            .Where(x => !x.IsDelete)
            .OrderBy(x => x.CompanyName)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<ListingStatus>> GetListingStatusesAsync(CancellationToken ct = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        return await context.ListingStatuses
            .AsNoTracking()
            .Where(x => x.IsActive)
            .OrderBy(x => x.Description)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<BuildingClass>> GetBuildingClassesAsync(CancellationToken ct = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        return await context.BuildingClasses
            .AsNoTracking()
            .OrderBy(x => x.Description)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<LeaseListingType>> GetLeaseListingTypesAsync(CancellationToken ct = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        return await context.LeaseListingTypes
            .AsNoTracking()
            .Where(x => x.Active)
            .OrderBy(x => x.Description)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<RateTimePeriod>> GetRateTimePeriodsAsync(CancellationToken ct = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        return await context.RateTimePeriods
            .AsNoTracking()
            .Where(x => x.Active)
            .OrderBy(x => x.SortOrder)
            .ThenBy(x => x.Description)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<PropertyCondition>> GetPropertyConditionsAsync(CancellationToken ct = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        return await context.PropertyConditions
            .AsNoTracking()
            .Where(x => x.Active)
            .OrderBy(x => x.Description)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<LeaseCategory>> GetLeaseCategoriesAsync(CancellationToken ct = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        return await context.LeaseCategories
            .AsNoTracking()
            .OrderBy(x => x.Name)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<AcquisitionCriteriaType>> GetAcquisitionCriteriaTypesAsync(CancellationToken ct = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        return await context.AcquisitionCriteriaTypes
            .AsNoTracking()
            .Where(x => x.Status == 1)
            .OrderBy(x => x.Name)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<AcquisitionCriteriaSubType>> GetAcquisitionCriteriaSubTypesAsync(CancellationToken ct = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        return await context.AcquisitionCriteriaSubTypes
            .AsNoTracking()
            .Where(x => x.Status == 1)
            .OrderBy(x => x.Name)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<PreferredModule>> GetPreferredModulesAsync(CancellationToken ct = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        return await context.PreferredModules
            .AsNoTracking()
            .Where(x => x.Status == 1)
            .OrderBy(x => x.Name)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<AcquisitionCriteriaType>> GetAcquisitionCriteriaTypesWithSubTypesByRegionsAsync(
        int moduleId,
        IEnumerable<int>? regionIds,
        CancellationToken ct = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        var query = context.AcquisitionCriteriaTypes
            .AsNoTracking()
            .Where(x => x.ModuleId == moduleId && x.Status == 1);

        if (regionIds != null && regionIds.Any() && !regionIds.Contains(117))
        {
            var regionList = regionIds.ToList();
            query = query.Where(x => x.RegionId != null && regionList.Contains(x.RegionId.Value));
        }

        return await query
            .Include(x => x.SubTypes.Where(s => s.Status == 1))
            .OrderBy(x => x.Name)
            .ToListAsync(ct);
    }
}
