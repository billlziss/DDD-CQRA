namespace ContentService.Domain.Entities;

/// <summary>
/// Represents a preferred module (maps to PreferredModules table).
/// Used for property type preferences.
/// </summary>
public class PreferredModule
{
    public int Id { get; private set; }
    public string? Name { get; private set; }
    public short Status { get; private set; } // PreferredModules table uses smallint (short), not int

    protected PreferredModule() { }
}
