namespace ContentService.Domain.Entities;

/// <summary>
/// Tracks history for non-hosted insight page visits.
/// </summary>
public class InsightsPageTrackHistory
{
    public int Id { get; private set; }
    public int? InsightId { get; private set; }
    public int? UserId { get; private set; }
    public string? UserIP { get; private set; }
    public string? Token { get; private set; }
    public int? ConfigurationId { get; private set; }
    public int? HostedConfigurationId { get; private set; }
    public int? Status { get; private set; }
    public int? CreatedBy { get; private set; }
    public DateTime? CreatedDate { get; private set; }

    protected InsightsPageTrackHistory() { }

    public static InsightsPageTrackHistory Create(
        int insightId,
        int? userId,
        string userIP,
        string token,
        int configurationId,
        int hostedConfigurationId)
    {
        return new InsightsPageTrackHistory
        {
            InsightId = insightId,
            UserId = userId,
            UserIP = userIP,
            Token = token,
            ConfigurationId = configurationId,
            HostedConfigurationId = hostedConfigurationId,
            Status = 1,
            CreatedBy = userId,
            CreatedDate = DateTime.UtcNow
        };
    }

    public void MarkAsUsed()
    {
        Status = 2;
    }
}
