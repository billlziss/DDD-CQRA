using ContentService.Domain.Entities;

namespace ContentService.Domain.Interfaces;

/// <summary>
/// Repository interface for static/lookup data.
/// </summary>
public interface IStaticDataRepository
{
    Task<IEnumerable<ExchangeStatus>> GetExchangeStatusesAsync(CancellationToken ct = default);
    Task<IEnumerable<IndustryRole>> GetIndustryRolesAsync(CancellationToken ct = default);
    Task<IEnumerable<BrokerType>> GetBrokerTypesAsync(CancellationToken ct = default);
    Task<IEnumerable<InvestorType>> GetInvestorTypesAsync(CancellationToken ct = default);
    Task<IEnumerable<SpaceNeeds>> GetSpaceNeedsAsync(CancellationToken ct = default);
    Task<IEnumerable<Country>> GetCountriesAsync(CancellationToken ct = default);
    Task<IEnumerable<State>> GetStatesAsync(CancellationToken ct = default);
    Task<IEnumerable<State>> GetStatesByCountryAsync(int countryId, CancellationToken ct = default);
    Task<IEnumerable<Company>> GetCompaniesAsync(CancellationToken ct = default);
    Task<IEnumerable<ListingStatus>> GetListingStatusesAsync(CancellationToken ct = default);
    Task<IEnumerable<BuildingClass>> GetBuildingClassesAsync(CancellationToken ct = default);
    Task<IEnumerable<LeaseListingType>> GetLeaseListingTypesAsync(CancellationToken ct = default);
    Task<IEnumerable<RateTimePeriod>> GetRateTimePeriodsAsync(CancellationToken ct = default);
    Task<IEnumerable<PropertyCondition>> GetPropertyConditionsAsync(CancellationToken ct = default);
    Task<IEnumerable<LeaseCategory>> GetLeaseCategoriesAsync(CancellationToken ct = default);
    Task<IEnumerable<AcquisitionCriteriaType>> GetAcquisitionCriteriaTypesAsync(CancellationToken ct = default);
    Task<IEnumerable<AcquisitionCriteriaType>> GetAcquisitionCriteriaTypesByModuleAndRegionAsync(int moduleId, int regionId, CancellationToken ct = default);
    Task<IEnumerable<AcquisitionCriteriaSubType>> GetAcquisitionCriteriaSubTypesAsync(CancellationToken ct = default);
    Task<IEnumerable<AcquisitionCriteriaSubType>> GetAcquisitionCriteriaSubTypesByTypeAsync(int acquisitionTypeId, CancellationToken ct = default);
    Task<IEnumerable<PreferredModule>> GetPreferredModulesAsync(CancellationToken ct = default);
    Task<IEnumerable<AcquisitionCriteriaType>> GetAcquisitionCriteriaTypesWithSubTypesByRegionsAsync(int moduleId, IEnumerable<int>? regionIds, CancellationToken ct = default);
}
