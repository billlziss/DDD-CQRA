namespace PropertyService.Domain.Interfaces;

/// <summary>
/// Service interface for press release operations.
/// </summary>
public interface IPressReleaseService
{
    /// <summary>
    /// Gets press release information for a property.
    /// </summary>
    Task<PressReleaseInfo?> GetPressReleaseInfoAsync(int propertyId, CancellationToken ct = default);

    /// <summary>
    /// Adds press release history record.
    /// </summary>
    Task AddPressReleaseHistoryAsync(
        int propertyId,
        int userId,
        string fileName,
        string ipAddress,
        int configurationId,
        CancellationToken ct = default);
}

/// <summary>
/// Press release information model.
/// </summary>
public class PressReleaseInfo
{
    public int IsPressReleaseFile { get; set; }
    public string? PressReleaseFile { get; set; }
    public string? PressReleaseLink { get; set; }
}

