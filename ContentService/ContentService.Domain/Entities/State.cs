namespace ContentService.Domain.Entities;

/// <summary>
/// Represents a US state lookup value (maps to States table).
/// </summary>
public class State
{
    public int Id { get; private set; }
    public string? Code { get; private set; }
    public string? StateName { get; private set; }
    // Note: States table doesn't have CountryId or Active columns in datum_api

    // Convenience property for consistent API
    public string? Name => StateName;

    protected State() { }
}
