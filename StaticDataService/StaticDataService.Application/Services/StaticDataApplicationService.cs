using Datum.Shared.Api;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using StaticDataService.Application.Models;
using StaticDataService.Domain.Interfaces;

namespace StaticDataService.Application.Services;

public class StaticDataApplicationService : IStaticDataService
{
    private readonly IStaticDataRepository _repository;
    private readonly IMemoryCache _cache;
    private readonly ILogger<StaticDataApplicationService> _logger;

    private const string CacheKey = "StaticData_All";
    private static readonly TimeSpan CacheExpiration = TimeSpan.FromHours(24);
    private const int ContactStatesModuleId = 2;

    public StaticDataApplicationService(
        IStaticDataRepository repository,
        IMemoryCache cache,
        ILogger<StaticDataApplicationService> logger)
    {
        _repository = repository;
        _cache = cache;
        _logger = logger;
    }

    public async Task<Result<StaticDataResponseModel>> GetStaticDataAsync(CancellationToken ct = default)
    {
        if (_cache.TryGetValue(CacheKey, out StaticDataResponseModel? cached) && cached != null)
        {
            _logger.LogDebug("Static data retrieved from cache");
            return Result<StaticDataResponseModel>.Success(cached);
        }

        var exchangeStatuses = await _repository.GetExchangeStatusesAsync(ct);
        var industryRoles = await _repository.GetIndustryRolesAsync(ct);
        var brokerTypes = await _repository.GetBrokerTypesAsync(ct);
        var investorTypes = await _repository.GetInvestorTypesAsync(ct);
        var spaceNeeds = await _repository.GetSpaceNeedsAsync(ct);
        var countries = await _repository.GetCountriesAsync(ct);
        var states = await _repository.GetStatesAsync(ct);
        var companies = await _repository.GetCompaniesAsync(ct);
        var listingStatuses = await _repository.GetListingStatusesAsync(ct);
        var buildingClasses = await _repository.GetBuildingClassesAsync(ct);
        var leaseListingTypes = await _repository.GetLeaseListingTypesAsync(ct);
        var rateTimePeriods = await _repository.GetRateTimePeriodsAsync(ct);
        var propertyConditions = await _repository.GetPropertyConditionsAsync(ct);
        var leaseCategories = await _repository.GetLeaseCategoriesAsync(ct);
        var acquisitionTypes = await _repository.GetAcquisitionCriteriaTypesAsync(ct);
        var acquisitionSubTypes = await _repository.GetAcquisitionCriteriaSubTypesAsync(ct);
        var preferredModules = await _repository.GetPreferredModulesAsync(ct);

        var response = new StaticDataResponseModel
        {
            ExchangeStatus = exchangeStatuses.ToDictionary(x => x.Id, x => x.ExchangeStatusName ?? ""),
            IndustryRole = industryRoles.ToDictionary(x => x.Id, x => x.Role ?? ""),
            BrokerType = brokerTypes.ToDictionary(x => x.Id, x => x.Type ?? ""),
            InvestorType = investorTypes.ToDictionary(x => x.Id, x => x.Type ?? ""),
            SpaceNeeds = spaceNeeds.ToDictionary(x => x.Id, x => x.Name ?? ""),
            Countries = countries.Select(x => new CodeNameDto { Code = x.Code, Name = x.Name }).ToDictionary(x => x.Code ?? "", x => x.Name ?? ""),
            States = states.Select(x => new CodeNameDto { Code = x.Code, Name = x.Name }).ToDictionary(x => x.Code ?? "", x => x.Name ?? ""),
            Companies = companies.Select(c => new CompanyDto { Label = c.Name ?? "", Value = c.Name ?? "" }).ToList(),
            ListingStatuses = listingStatuses.ToDictionary(x => x.Id, x => x.Name ?? ""),
            BuildingClasses = buildingClasses.ToDictionary(x => x.Id, x => x.Name ?? ""),
            LeaseListingTypes = leaseListingTypes.ToDictionary(x => x.Id, x => x.Name ?? ""),
            RateTimePeriods = rateTimePeriods.ToDictionary(x => x.Id, x => x.Name ?? ""),
            PropertyConditions = propertyConditions.ToDictionary(x => x.Id, x => x.Name ?? ""),
            LeaseCategories = leaseCategories.ToDictionary(x => x.Id, x => x.Name ?? ""),
            AcquisitionCriteriaTypes = acquisitionTypes.ToDictionary(x => x.Id, x => x.Name ?? ""),
            AcquisitionCriteriaSubTypes = acquisitionSubTypes.ToDictionary(x => x.Id, x => x.Name ?? ""),
            PreferredModules = preferredModules.ToDictionary(x => x.Id, x => x.Name ?? ""),
            Cities = GetCitiesList()
        };

        _logger.LogInformation("Static data loaded: {Count} items",
            exchangeStatuses.Count() + industryRoles.Count() + brokerTypes.Count() +
            investorTypes.Count() + spaceNeeds.Count());

        _cache.Set(CacheKey, response, CacheExpiration);

        return Result<StaticDataResponseModel>.Success(response);
    }

    public async Task<Result<RegionCriteriaResponseModel>> GetRegionCriteriaAsync(List<int>? regionIds, CancellationToken ct = default)
    {
        List<int>? regionIdsToFilter = null;
        if (regionIds != null && regionIds.Any() && !regionIds.Contains(117))
            regionIdsToFilter = regionIds;

        _logger.LogInformation("GetRegionCriteria: ModuleId={ModuleId}, RegionIds={RegionIds}",
            ContactStatesModuleId,
            regionIdsToFilter != null ? string.Join(",", regionIdsToFilter) : "all");

        var acquisitionTypes = await _repository.GetAcquisitionCriteriaTypesWithSubTypesByRegionsAsync(
            ContactStatesModuleId, regionIdsToFilter, ct);

        var response = new RegionCriteriaResponseModel
        {
            Data = acquisitionTypes.Select(t => new AcquisitionCriteriaTypeDto
            {
                Id = t.Id,
                Name = t.Name,
                ModuleId = t.ModuleId,
                RegionId = t.RegionId,
                Status = t.Status,
                SubTypes = t.SubTypes.Select(s => new AcquisitionCriteriaSubTypeDto
                {
                    Id = s.Id,
                    Name = s.Name,
                    AcquisitionTypeId = s.AcquisitionTypeId,
                    Status = s.Status
                }).ToList()
            }).ToList(),
            Acquisition = new UserAcquisitionCriteriaDto()
        };

        _logger.LogInformation("GetRegionCriteria completed: {Count} types returned", response.Data.Count);

        return Result<RegionCriteriaResponseModel>.Success(response);
    }

    private static List<CityDto> GetCitiesList()
    {
        var cities = new[]
        {
            "Abilene", "Akron", "Albuquerque", "Alexandria", "Allen", "Allentown", "Amarillo", "Anaheim", "Anchorage", "Ann Arbor", "Antioch", "Arlington", "Arvada",
            "Athens", "Atlanta", "Augusta", "Aurora", "Austin", "Bakersfield", "Baltimore", "Baton Rouge", "Beaumont", "Bellevue", "Bend", "Berkeley", "Billings", "Birmingham",
            "Boise", "Boston", "Boulder", "Bridgeport", "Broken Arrow", "Brownsville", "Buffalo", "Burbank", "Cambridge", "Cape Coral", "Carlsbad", "Carmel", "Carrollton",
            "Cary", "Cedar Rapids", "Centennial", "Chandler", "Charleston", "Charlotte", "Chattanooga", "Chesapeake", "Chicago", "Chico", "Chula Vista", "Cincinnati",
            "Clarksville", "Clearwater", "Cleveland", "Clinton", "Clovis", "College Station", "Colorado Springs", "Columbia", "Columbus", "Concord", "Coral Springs",
            "Corona", "Corpus Christi", "Costa Mesa", "Dallas", "Daly City", "Davenport", "Davie", "Dayton", "Denton", "Denver", "Des Moines", "Detroit", "Downey", "Durham",
            "Edinburg", "El Cajon", "El Monte", "El Paso", "Elgin", "Elizabeth", "Elk Grove", "Escondido", "Eugene", "Evansville", "Everett", "Fairfield", "Fargo",
            "Fayetteville", "Fontana", "Fort Collins", "Fort Lauderdale", "Fort Wayne", "Fort Worth", "Fremont", "Fresno", "Frisco", "Fullerton", "Gainesville", "Garden Grove",
            "Garland", "Gilbert", "Glendale", "Grand Prairie", "Grand Rapids", "Greeley", "Green Bay", "Greensboro", "Gresham", "Hampton", "Hartford", "Hayward", "Henderson",
            "Hialeah", "High Point", "Hillsboro", "Hollywood", "Honolulu", "Houston", "Huntington Beach", "Huntsville", "Independence", "Indianapolis", "Inglewood", "Irvine",
            "Irving", "Jackson", "Jacksonville", "Jersey City", "Joliet", "Jurupa Valley", "Kansas City", "Kansas City", "Kent", "Killeen", "Knoxville", "Lafayette",
            "Lakeland", "Lakewood", "Lancaster", "Lansing", "Laredo", "Las Cruces", "Las Vegas", "League City", "Lewisville", "Lexington", "Lincoln", "Little Rock",
            "Long Beach", "Los Angeles", "Louisville", "Lowell", "Lubbock", "Macon", "Madison", "Manchester", "McAllen", "McKinney", "Memphis", "Meridian", "Mesa",
            "Mesquite", "Miami", "Miami Gardens", "Midland", "Milwaukee", "Minneapolis", "Miramar", "Mobile", "Modesto", "Montgomery", "Moreno Valley", "Murfreesboro",
            "Murrieta", "Naperville", "Nashville", "New Haven", "New Orleans", "New York", "Newark", "Newport News", "Newport Beach", "Norfolk", "Norman", "North Charleston",
            "North Las Vegas", "Norwalk", "Oakland", "Oceanside", "Odessa", "Oklahoma City", "Olathe", "Omaha", "Ontario", "Orange", "Orlando", "Overland Park", "Oxnard",
            "Palm Bay", "Palmdale", "Pasadena", "Paterson", "Pearland", "Pembroke Pines", "Peoria", "Philadelphia", "Phoenix", "Pittsburgh", "Plano", "Pomona", "Pompano Beach",
            "Port St. Lucie", "Portland", "Providence", "Provo", "Pueblo", "Raleigh", "Rancho Cucamonga", "Reno", "Renton", "Rialto", "Richardson", "Richmond", "Riverside",
            "Rochester", "Rockford", "Roseville", "Round Rock", "Sacramento", "Saint Paul", "Salem", "Salinas", "Salt Lake City", "San Angelo", "San Antonio", "San Bernardino",
            "San Diego", "San Francisco", "San Jose", "San Mateo", "Sandy Springs", "Santa Ana", "Santa Clara", "Santa Clarita", "Santa Maria", "Santa Rosa", "Savannah",
            "Scottsdale", "Seattle", "Shreveport", "Simi Valley", "Sioux Falls", "South Bend", "Sparks", "Spokane", "Spokane Valley", "Springfield", "St. Louis",
            "St. Petersburg", "Stamford", "Sterling Heights", "Stockton", "Sugar Land", "Sunnyvale", "Surprise", "Syracuse", "Tacoma", "Tallahassee", "Tampa", "Temecula",
            "Tempe", "Thornton", "Thousand Oaks", "Toledo", "Topeka", "Torrance", "Tucson", "Tulsa", "Tuscaloosa", "Tyler", "Vacaville", "Vallejo", "Vancouver", "Ventura",
            "Victorville", "Virginia Beach", "Visalia", "Vista", "Waco", "Warren", "Washington", "Waterbury", "West Covina", "West Jordan", "West Palm Beach",
            "West Valley City", "Westminster", "Wichita", "Wichita Falls", "Wilmington", "Winston\u2013Salem", "Woodbridge", "Worcester", "Yonkers"
        };
        return cities.Select(c => new CityDto { Label = c, Value = c }).ToList();
    }
}
