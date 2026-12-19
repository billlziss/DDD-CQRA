namespace StaticDataService.Domain.Entities;

public class ExchangeStatus
{
    public int Id { get; private set; }
    public string? ExchangeStatusName { get; private set; }
    public string? Code { get; private set; }
    public bool Active { get; private set; }

    protected ExchangeStatus() { }
}
