namespace StaticDataService.Application.Models;

public class StaticDataResponseModel
{
    public Dictionary<int, string> ExchangeStatus { get; set; } = new();
    public Dictionary<int, string> IndustryRole { get; set; } = new();
    public Dictionary<int, string> BrokerType { get; set; } = new();
    public Dictionary<int, string> InvestorType { get; set; } = new();
    public Dictionary<int, string> SpaceNeeds { get; set; } = new();
    public Dictionary<string, string> Countries { get; set; } = new();
    public Dictionary<string, string> States { get; set; } = new();
    public List<CompanyDto> Companies { get; set; } = new();
    public List<CityDto> Cities { get; set; } = new();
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
