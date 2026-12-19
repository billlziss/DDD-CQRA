namespace StaticDataService.Domain.Entities;

public class AcquisitionCriteriaSubType
{
    public int Id { get; private set; }
    public string? Name { get; private set; }
    public int? AcquisitionTypeId { get; private set; }
    public short Status { get; private set; } // smallint in database

    public AcquisitionCriteriaType? AcquisitionType { get; private set; }

    protected AcquisitionCriteriaSubType() { }
}
