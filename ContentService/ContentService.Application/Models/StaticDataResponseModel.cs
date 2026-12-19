namespace ContentService.Application.Models;

/// <summary>
/// Response model for static data.
/// Returns data as dictionaries matching datum_child_api format.
/// </summary>
public class StaticDataResponseModel
{
    public Dictionary<int, string> ExchangeStatus { get; set; } = new();
    public Dictionary<int, string> IndustryRole { get; set; } = new();
    public Dictionary<int, string> BrokerType { get; set; } = new();
    public Dictionary<int, string> InvestorType { get; set; } = new();
    public Dictionary<int, string> SpaceNeeds { get; set; } = new();
    public Dictionary<string, string> Countries { get; set; } = new(); // Keyed by Code
    public Dictionary<string, string> States { get; set; } = new(); // Keyed by Code
    public List<CompanyDto> Companies { get; set; } = new(); // Array format with label/value
    public List<CityDto> Cities { get; set; } = new(); // Array format with label/value
    public Dictionary<int, string> ListingStatuses { get; set; } = new();
    public Dictionary<int, string> BuildingClasses { get; set; } = new();
    public Dictionary<int, string> LeaseListingTypes { get; set; } = new();
    public Dictionary<int, string> RateTimePeriods { get; set; } = new();
    public Dictionary<int, string> PropertyConditions { get; set; } = new();
    public Dictionary<int, string> LeaseCategories { get; set; } = new();
    public Dictionary<int, string> AcquisitionCriteriaTypes { get; set; } = new();
    public Dictionary<int, string> AcquisitionCriteriaSubTypes { get; set; } = new();
    public Dictionary<int, string> PreferredModules { get; set; } = new();
}
