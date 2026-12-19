namespace AuthService.Application.Models;

/// <summary>
/// Request model for update profile endpoint (datum_child_api compatibility).
/// </summary>
public sealed class UpdateProfileRequestModel
{
    public int Step { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Street { get; set; }
    public string? Country { get; set; }
    public string? City { get; set; }
    public string? ZipCode { get; set; }
    public string? IAm { get; set; }
}
