namespace ContentService.Domain.Entities;

/// <summary>
/// Represents an exchange status lookup value (maps to ExchangeStatus table).
/// </summary>
public class ExchangeStatus
{
    public int Id { get; private set; }
    public string? ExchangeStatusName { get; private set; }
    public string? Code { get; private set; }
    public bool Active { get; private set; }

    protected ExchangeStatus() { }
}
