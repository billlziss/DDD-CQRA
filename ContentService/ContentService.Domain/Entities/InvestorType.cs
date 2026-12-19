namespace ContentService.Domain.Entities;

/// <summary>
/// Represents an investor type lookup value (maps to InvestorTypes table).
/// </summary>
public class InvestorType
{
    public int Id { get; private set; }
    public string? Type { get; private set; }
    public bool Active { get; private set; }

    protected InvestorType() { }
}
