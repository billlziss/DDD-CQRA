namespace StaticDataService.Domain.Entities;

public class AcquisitionCriteriaType
{
    public int Id { get; private set; }
    public string? Name { get; private set; }
    // ModuleId values: 2=Contact states, 6=Lease types, 11=Regions, 14=Space subtypes
    public int? ModuleId { get; private set; }
    public int? RegionId { get; private set; }
    public short Status { get; private set; } // smallint in database

    public ICollection<AcquisitionCriteriaSubType> SubTypes { get; private set; } = new List<AcquisitionCriteriaSubType>();

    protected AcquisitionCriteriaType() { }
}
