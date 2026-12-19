namespace StaticDataService.Domain.Entities;

public class BrokerType
{
    public int Id { get; private set; }
    public string? Type { get; private set; }
    public bool Active { get; private set; }
    public bool IsAdminType { get; private set; }

    protected BrokerType() { }
}
