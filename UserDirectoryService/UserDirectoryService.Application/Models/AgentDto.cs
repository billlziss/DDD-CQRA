namespace UserDirectoryService.Application.Models;

/// <summary>
/// Data transfer object representing an agent (user) with address details.
/// Composite of Users + UserContactMapping + UserAddressDetails.
/// </summary>
public class AgentDto
{
    public int Id { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public string? Title { get; set; }
    public string? ProfileImage { get; set; }
    public string? Username { get; set; }
    public string? Bio { get; set; }
    public string? LinkedIn { get; set; }
    public int? UserTypeId { get; set; }
    public int? Status { get; set; }
    public int? ConfigurationId { get; set; }
    public bool? IsSuperAuthorizedAccount { get; set; }
    public bool? IsWebsiteVisibility { get; set; }
    public int? DisplayOrder { get; set; }

    // Address details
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
