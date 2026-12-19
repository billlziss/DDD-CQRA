namespace ContentService.Domain.Entities;

/// <summary>
/// Tracks page views for insights.
/// </summary>
public class InsightPageTracking
{
    public int Id { get; private set; }
    public int? UserId { get; private set; }
    public int InsightId { get; private set; }
    public string? UserIP { get; private set; }
    public bool? BrowseFromMobile { get; private set; }
    public DateTime DateEntered { get; private set; }
    public DateTime? LastModifiedAt { get; private set; }
    public int? ConfigurationId { get; private set; }
    public int? HostedConfigurationId { get; private set; }

    protected InsightPageTracking() { }

    public static InsightPageTracking Create(
        int insightId,
        int? userId,
        string? userIP,
        bool? browseFromMobile,
        int? configurationId,
        int? hostedConfigurationId)
    {
        return new InsightPageTracking
        {
            InsightId = insightId,
            UserId = userId,
            UserIP = userIP,
            BrowseFromMobile = browseFromMobile,
            ConfigurationId = configurationId,
            HostedConfigurationId = hostedConfigurationId,
            DateEntered = DateTime.UtcNow,
            LastModifiedAt = DateTime.UtcNow
        };
    }
}
