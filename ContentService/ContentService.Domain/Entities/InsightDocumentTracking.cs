namespace ContentService.Domain.Entities;

/// <summary>
/// Tracks document downloads for insights.
/// </summary>
public class InsightDocumentTracking
{
    public int Id { get; private set; }
    public int? UserId { get; private set; }
    public int InsightId { get; private set; }
    public string? UserIP { get; private set; }
    public DateTime DateEntered { get; private set; }
    public DateTime? LastModifiedAt { get; private set; }
    public int? ConfigurationId { get; private set; }
    public int? HostedConfigurationId { get; private set; }

    protected InsightDocumentTracking() { }

    public static InsightDocumentTracking Create(
        int insightId,
        int? userId,
        string? userIP,
        int? configurationId,
        int? hostedConfigurationId)
    {
        return new InsightDocumentTracking
        {
            InsightId = insightId,
            UserId = userId,
            UserIP = userIP,
            ConfigurationId = configurationId,
            HostedConfigurationId = hostedConfigurationId,
            DateEntered = DateTime.UtcNow,
            LastModifiedAt = DateTime.UtcNow
        };
    }
}
