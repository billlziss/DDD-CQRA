namespace ContentService.Domain.Entities;

/// <summary>
/// Represents a broker type lookup value (maps to BrokerTypes table).
/// </summary>
public class BrokerType
{
    public int Id { get; private set; }
    public string? Type { get; private set; }
    public bool Active { get; private set; }
    public bool IsAdminType { get; private set; }

    protected BrokerType() { }
}
