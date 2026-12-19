namespace ContentService.Domain.Entities;

/// <summary>
/// Represents a company lookup value (maps to Companies table).
/// </summary>
public class Company
{
    public int Id { get; private set; }
    public string? CompanyName { get; private set; }
    public bool IsDelete { get; private set; }

    // Convenience property for consistent API - Active means not deleted
    public bool Active => !IsDelete;
    public string? Name => CompanyName;

    protected Company() { }
}
