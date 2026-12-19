namespace StaticDataService.Domain.Entities;

public class Country
{
    public int Id { get; private set; }
    public string? Code { get; private set; }
    public string? CountryName { get; private set; }
    public bool Active { get; private set; }

    public string? Name => CountryName;

    protected Country() { }
}
