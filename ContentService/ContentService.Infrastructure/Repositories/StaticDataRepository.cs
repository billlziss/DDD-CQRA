using ContentService.Domain.Entities;
using ContentService.Domain.Interfaces;
using ContentService.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace ContentService.Infrastructure.Repositories;

/// <summary>
/// Repository implementation for static/lookup data.
/// Uses IDbContextFactory to create separate DbContext instances for each operation,
/// preventing concurrency issues when multiple queries are executed.
/// </summary>
public class StaticDataRepository : IStaticDataRepository
{
    private readonly IDbContextFactory<ContentServiceDbContext> _contextFactory;

    public StaticDataRepository(IDbContextFactory<ContentServiceDbContext> contextFactory)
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
            // Countries table doesn't have Active column - return all
            .OrderBy(x => x.CountryName)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<State>> GetStatesAsync(CancellationToken ct = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        return await context.States
            .AsNoTracking()
            // States table doesn't have Active column - return all
            .OrderBy(x => x.StateName)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<State>> GetStatesByCountryAsync(int countryId, CancellationToken ct = default)
    {
        // Note: States table doesn't have CountryId column in datum_api
        // Returning all states since we can't filter by country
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
            .Where(x => x.IsActive) // PropertyStatus table uses IsActive, not Active
            .OrderBy(x => x.Description)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<BuildingClass>> GetBuildingClassesAsync(CancellationToken ct = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        return await context.BuildingClasses
            .AsNoTracking()
            // BuildingClass table doesn't have Active column - return all
            .OrderBy(x => x.Description)
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<LeaseListingType>> GetLeaseListingTypesAsync(CancellationToken ct = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        return await context.LeaseListingTypes
            .AsNoTracking()
            .Where(x => x.Active)
            .OrderBy(x => x.Description) // LeaseListingType table uses Description, not Name
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<RateTimePeriod>> GetRateTimePeriodsAsync(CancellationToken ct = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        return await context.RateTimePeriods
            .AsNoTracking()
            .Where(x => x.Active)
            .OrderBy(x => x.SortOrder) // RateTimePeriod table uses SortOrder, not DisplayOrder
            .ThenBy(x => x.Description) // RateTimePeriod table uses Description, not Name
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<PropertyCondition>> GetPropertyConditionsAsync(CancellationToken ct = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        return await context.PropertyConditions
            .AsNoTracking()
            .Where(x => x.Active)
            .OrderBy(x => x.Description) // PropertyConditions table uses Description, not Name
            .ToListAsync(ct);
    }

    public async Task<IEnumerable<LeaseCategory>> GetLeaseCategoriesAsync(CancellationToken ct = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        return await context.LeaseCategories
            .AsNoTracking()
            // LeaseCategory table doesn't have Active column - return all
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

    public async Task<IEnumerable<AcquisitionCriteriaType>> GetAcquisitionCriteriaTypesByModuleAndRegionAsync(int moduleId, int regionId, CancellationToken ct = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        return await context.AcquisitionCriteriaTypes
            .AsNoTracking()
            .Where(x => x.Status == 1 && x.ModuleId == moduleId && x.RegionId == regionId)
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

    public async Task<IEnumerable<AcquisitionCriteriaSubType>> GetAcquisitionCriteriaSubTypesByTypeAsync(int acquisitionTypeId, CancellationToken ct = default)
    {
        await using var context = await _contextFactory.CreateDbContextAsync(ct);
        return await context.AcquisitionCriteriaSubTypes
            .AsNoTracking()
            .Where(x => x.Status == 1 && x.AcquisitionTypeId == acquisitionTypeId)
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
        var baseQuery = context.AcquisitionCriteriaTypes
            .AsNoTracking()
            .Where(x => x.ModuleId == moduleId && x.Status == 1);

        // If regionIds is provided and doesn't contain 117 (all regions), filter by region
        if (regionIds != null && regionIds.Any() && !regionIds.Contains(117))
        {
            var regionList = regionIds.ToList();
            baseQuery = baseQuery.Where(x => x.RegionId != null && regionList.Contains(x.RegionId.Value));
        }

        return await baseQuery
            .Include(x => x.SubTypes.Where(s => s.Status == 1))
            .OrderBy(x => x.Name)
            .ToListAsync(ct);
    }
}
