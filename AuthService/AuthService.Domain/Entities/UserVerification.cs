namespace AuthService.Domain.Entities;

/// <summary>
/// Verification flags for a user (email/mobile/account).
/// Maps to existing table: UserVerification.
/// </summary>
public class UserVerification
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public bool? IsEmailVerified { get; set; }

    public int? EmailVerifiedBy { get; set; }

    public DateTime? EmailVerifiedDatetime { get; set; }

    public bool? IsMobileVerified { get; set; }

    public DateTime? MobileVerificationDatetime { get; set; }

    public string? VerificationId { get; set; }

    public bool? IsAccountVerified { get; set; }

    public int? AccountVerifiedBy { get; set; }

    public DateTime? AccountVerifiedDatetime { get; set; }

    public DateTime? VerificationExpiryDate { get; set; }

    public int? AcquisitionCriteriaUpdatedBy { get; set; }

    public DateTime? AcquisitionCriteriaDate { get; set; }

    public int? ConfigurationId { get; set; }

    public int? HostedConfigurationId { get; set; }
}



