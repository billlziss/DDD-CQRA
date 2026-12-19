namespace PropertyService.Domain.Entities;

/// <summary>
/// Represents user address details. Populated from AuthService HTTP response.
/// </summary>
public class UserAddressDetails
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string? Street { get; set; }
    public string? Suite { get; set; }
    public string? City { get; set; }
    public string? State { get; set; }
    public string? ZipCode { get; set; }
    public string? Address { get; set; }
    public string? Country { get; set; }
    public string? WorkPhone { get; set; }
    public string? MobilePhone { get; set; }
}
