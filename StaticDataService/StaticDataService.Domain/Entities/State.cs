namespace StaticDataService.Domain.Entities;

public class State
{
    public int Id { get; private set; }
    public string? Code { get; private set; }
    public string? StateName { get; private set; }
    // States table has no CountryId or Active columns in datum_api

    public string? Name => StateName;

    protected State() { }
}
