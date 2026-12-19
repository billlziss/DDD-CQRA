namespace StaticDataService.Domain.Entities;

public class IndustryRole
{
    public int Id { get; private set; }
    public string? Role { get; private set; }
    public short? DisplayOrder { get; private set; } // short (Int16) in database
    public bool Active { get; private set; }

    protected IndustryRole() { }
}
