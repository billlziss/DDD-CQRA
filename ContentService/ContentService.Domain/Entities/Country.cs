namespace ContentService.Domain.Entities;

/// <summary>
/// Represents a country lookup value (maps to Countries table).
/// </summary>
public class Country
{
    public int Id { get; private set; }
    public string? Code { get; private set; }
    public string? CountryName { get; private set; }
    public bool Active { get; private set; }

    // Convenience property for consistent API
    public string? Name => CountryName;

    protected Country() { }
}
