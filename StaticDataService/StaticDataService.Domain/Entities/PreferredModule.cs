namespace StaticDataService.Domain.Entities;

public class PreferredModule
{
    public int Id { get; private set; }
    public string? Name { get; private set; }
    public short Status { get; private set; } // smallint in database

    protected PreferredModule() { }
}
