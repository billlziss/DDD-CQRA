namespace StaticDataService.Domain.Entities;

public class LeaseCategory
{
    public int Id { get; private set; }
    public string? Name { get; private set; }
    public bool Active { get; private set; }

    protected LeaseCategory() { }
}
