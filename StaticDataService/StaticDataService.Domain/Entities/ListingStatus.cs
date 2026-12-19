namespace StaticDataService.Domain.Entities;

public class ListingStatus
{
    public int Id { get; private set; }
    public string? Description { get; private set; }
    public bool IsActive { get; private set; } 

    public string? Name => Description;

    protected ListingStatus() { }
}
