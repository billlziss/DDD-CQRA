namespace ContentService.Application.Models;

/// <summary>
/// Response model for region criteria query.
/// Matches datum_child_api format for getStateCityBaseOnPrefferedRegion endpoint.
/// </summary>
public class RegionCriteriaResponseModel
{
    public List<AcquisitionCriteriaTypeDto> Data { get; set; } = new();
    public UserAcquisitionCriteriaDto Acquisition { get; set; } = new();
}

public class UserAcquisitionCriteriaDto
{
    public Dictionary<int, List<int>> AcquisitionCriteriaSubType { get; set; } = new();
    public List<int> AcquisitionCriteriaType { get; set; } = new();
}

public class AcquisitionCriteriaTypeDto
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public int? ModuleId { get; set; }
    public int? RegionId { get; set; }
    public int Status { get; set; }
    public List<AcquisitionCriteriaSubTypeDto> SubTypes { get; set; } = new();
}

public class AcquisitionCriteriaSubTypeDto
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public int? AcquisitionTypeId { get; set; }
    public int Status { get; set; }
}
