namespace StaticDataService.Domain.Entities;

public class InvestorType
{
    public int Id { get; private set; }
    public string? Type { get; private set; }
    public bool Active { get; private set; }

    protected InvestorType() { }
}
