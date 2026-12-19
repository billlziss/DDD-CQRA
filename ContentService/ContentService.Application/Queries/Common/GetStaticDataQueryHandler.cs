using ContentService.Application.Models;
using ContentService.Domain.Interfaces;
using Datum.Shared.Api;
using MediatR;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace ContentService.Application.Queries.Common;

/// <summary>
/// Handler for GetStaticDataQuery.
/// Returns all static/lookup data used by the application.
/// Matches datum_child_api format (dictionaries keyed by ID).
/// Performance: Uses caching to avoid re-fetching static data on every request.
/// </summary>
public class GetStaticDataQueryHandler : IRequestHandler<GetStaticDataQuery, Result<StaticDataResponseModel>>
{
    private readonly IStaticDataRepository _staticDataRepository;
    private readonly IMemoryCache _cache;
    private readonly ILogger<GetStaticDataQueryHandler> _logger;
    private const string CacheKey = "StaticData_All";
    private static readonly TimeSpan CacheExpiration = TimeSpan.FromHours(24); // Static data rarely changes

    public GetStaticDataQueryHandler(
        IStaticDataRepository staticDataRepository,
        IMemoryCache cache,
        ILogger<GetStaticDataQueryHandler> logger)
    {
        _staticDataRepository = staticDataRepository;
        _cache = cache;
        _logger = logger;
    }

    public async Task<Result<StaticDataResponseModel>> Handle(GetStaticDataQuery request, CancellationToken ct)
    {
        // Performance: Check cache first to avoid database queries
        if (_cache.TryGetValue(CacheKey, out StaticDataResponseModel? cachedData) && cachedData != null)
        {
            _logger.LogDebug("Static data retrieved from cache");
            return Result<StaticDataResponseModel>.Success(cachedData);
        }

        // Fetch all static data sequentially to avoid DbContext concurrency issues
        // Note: EF Core DbContext is not thread-safe, so parallel queries on the same instance will fail
        // Since these are read-only queries and we have caching, sequential execution is acceptable
        var exchangeStatuses = await _staticDataRepository.GetExchangeStatusesAsync(ct);
        var industryRoles = await _staticDataRepository.GetIndustryRolesAsync(ct);
        var brokerTypes = await _staticDataRepository.GetBrokerTypesAsync(ct);
        var investorTypes = await _staticDataRepository.GetInvestorTypesAsync(ct);
        var spaceNeeds = await _staticDataRepository.GetSpaceNeedsAsync(ct);
        var countries = await _staticDataRepository.GetCountriesAsync(ct);
        var states = await _staticDataRepository.GetStatesAsync(ct);
        var companies = await _staticDataRepository.GetCompaniesAsync(ct);
        var listingStatuses = await _staticDataRepository.GetListingStatusesAsync(ct);
        var buildingClasses = await _staticDataRepository.GetBuildingClassesAsync(ct);
        var leaseListingTypes = await _staticDataRepository.GetLeaseListingTypesAsync(ct);
        var rateTimePeriods = await _staticDataRepository.GetRateTimePeriodsAsync(ct);
        var propertyConditions = await _staticDataRepository.GetPropertyConditionsAsync(ct);
        var leaseCategories = await _staticDataRepository.GetLeaseCategoriesAsync(ct);
        var acquisitionCriteriaTypes = await _staticDataRepository.GetAcquisitionCriteriaTypesAsync(ct);
        var acquisitionCriteriaSubTypes = await _staticDataRepository.GetAcquisitionCriteriaSubTypesAsync(ct);
        var preferredModules = await _staticDataRepository.GetPreferredModulesAsync(ct);

        // Convert to dictionaries matching datum_child_api format
        var response = new StaticDataResponseModel
        {
            ExchangeStatus = exchangeStatuses
                .ToDictionary(x => x.Id, x => x.ExchangeStatusName ?? ""),
            IndustryRole = industryRoles
                .ToDictionary(x => x.Id, x => x.Role ?? ""),
            BrokerType = brokerTypes
                .ToDictionary(x => x.Id, x => x.Type ?? ""),
            InvestorType = investorTypes
                .ToDictionary(x => x.Id, x => x.Type ?? ""),
            SpaceNeeds = spaceNeeds
                .ToDictionary(x => x.Id, x => x.Name ?? ""),
            Countries = countries
                .Select(x => new { x.Code, x.Name })
                .ToDictionary(x => x.Code ?? "", x => x.Name ?? ""),
            States = states
                .Select(x => new { x.Code, x.Name })
                .ToDictionary(x => x.Code ?? "", x => x.Name ?? ""),
            // Companies as array with label/value format (matching PHP)
            Companies = companies
                .Select(c => new CompanyDto { Label = c.Name ?? "", Value = c.Name ?? "" })
                .ToList(),
            ListingStatuses = listingStatuses
                .ToDictionary(x => x.Id, x => x.Name ?? ""),
            BuildingClasses = buildingClasses
                .ToDictionary(x => x.Id, x => x.Name ?? ""),
            LeaseListingTypes = leaseListingTypes
                .ToDictionary(x => x.Id, x => x.Name ?? ""),
            RateTimePeriods = rateTimePeriods
                .ToDictionary(x => x.Id, x => x.Name ?? ""),
            PropertyConditions = propertyConditions
                .ToDictionary(x => x.Id, x => x.Name ?? ""),
            LeaseCategories = leaseCategories
                .ToDictionary(x => x.Id, x => x.Name ?? ""),
            AcquisitionCriteriaTypes = acquisitionCriteriaTypes
                .ToDictionary(x => x.Id, x => x.Name ?? ""),
            AcquisitionCriteriaSubTypes = acquisitionCriteriaSubTypes
                .ToDictionary(x => x.Id, x => x.Name ?? ""),
            PreferredModules = preferredModules
                .ToDictionary(x => x.Id, x => x.Name ?? ""),
            // Cities array (matching PHP cities() method)
            Cities = GetCitiesList()
        };

        _logger.LogInformation("GetStaticDataQuery completed: Retrieved {Count} static data items",
            exchangeStatuses.Count() + industryRoles.Count() + 
            brokerTypes.Count() + investorTypes.Count() + 
            spaceNeeds.Count());

        // Performance: Cache the result to avoid re-fetching on every request
        _cache.Set(CacheKey, response, CacheExpiration);
        _logger.LogDebug("Static data cached for {Hours} hours", CacheExpiration.TotalHours);

        return Result<StaticDataResponseModel>.Success(response);
    }

    private static List<CityDto> GetCitiesList()
    {
        // Cities list matching PHP CommonController::cities() method
        var cities = new[] {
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
            "West Valley City", "Westminster", "Wichita", "Wichita Falls", "Wilmington", "Winston–Salem", "Woodbridge", "Worcester", "Yonkers"
        };

        return cities.Select(c => new CityDto { Label = c, Value = c }).ToList();
    }
}

