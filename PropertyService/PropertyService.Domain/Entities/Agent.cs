namespace PropertyService.Domain.Entities;

/// <summary>
/// Represents an agent/user. Data is fetched from AuthService via HTTP.
/// PropertyService-owned data (Licenses, TeamCategories) is loaded from local DB.
/// </summary>
public class Agent
{
    public int Id { get; set; }
    public string? GuId { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public string? ProfileImage { get; set; }
    public string? Title { get; set; }
    public int? CompanyId { get; set; }
    public int? IndustryRoleId { get; set; }
    public int? InvestorTypeId { get; set; }
    public int? BrokerTypeId { get; set; }
    public string? LinkedIn { get; set; }
    public string? CorporateLicense { get; set; }
    public string? Bio { get; set; }
    public int? UserTypeId { get; set; }
    public int? Status { get; set; }
    public int? TeamSubCategoryId { get; set; }
    public string? Username { get; set; }
    public int? ConfigurationId { get; set; }
    public bool? IsSuperAuthorizedAccount { get; set; }
    public int? SubscriptionTypeId { get; set; }
    public DateTime? LastSiteLoginTime { get; set; }
    public bool? IsContactCreatedByDashboard { get; set; }
    public bool? IsLicenseAgreementAccepted { get; set; }
    public DateTime? NextUpdateDate { get; set; }
    public DateTime? ResetPassExpires { get; set; }
    public int? ExchangeStatusId { get; set; }
    public bool? IsRegistrationCompleted { get; set; }
    public bool? IsSocial { get; set; }
    public int? SocialMediaId { get; set; }
    public DateTime? CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }
    public int? CreatedBy { get; set; }
    public int? UpdatedBy { get; set; }
    public bool? IsWebsiteVisibility { get; set; }
    public int? DisplayOrder { get; set; }
    public string? NormalizedEmail { get; set; }
    public string? NormalizedUserName { get; set; }
    public int? SpaceNeedId { get; set; }

    // PropertyService-owned related data (loaded from local DB)
    public ICollection<UserLicense> Licenses { get; set; } = new List<UserLicense>();
    public UserAddressDetails? AddressDetails { get; set; }
    public ICollection<UserTeamCategory> TeamCategories { get; set; } = new List<UserTeamCategory>();
}
