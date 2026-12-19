namespace StaticDataService.Domain.Entities;

public class BuildingClass
{
    public int Id { get; private set; }
    public string? Description { get; private set; }
    public bool Active { get; private set; }

    public string? Name => Description;

    protected BuildingClass() { }
}
