namespace StaticDataService.Domain.Entities;

public class SpaceNeeds
{
    public int Id { get; private set; }
    public string? Name { get; private set; }
    public int? Order { get; private set; }
    public bool Active { get; private set; }

    protected SpaceNeeds() { }
}
