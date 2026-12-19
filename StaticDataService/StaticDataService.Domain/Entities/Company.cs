namespace StaticDataService.Domain.Entities;

public class Company
{
    public int Id { get; private set; }
    public string? CompanyName { get; private set; }
    public bool IsDelete { get; private set; }

    public bool Active => !IsDelete;
    public string? Name => CompanyName;

    protected Company() { }
}
