namespace AuthService.Domain.Entities;

/// <summary>
/// Email OTP tracking record.
/// Maps to existing table: EmailOtpVerification.
/// </summary>
public class EmailOtpVerification
{
    public int Id { get; set; }

    public string Email { get; set; } = string.Empty;

    public string Otp { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public bool IsVerified { get; set; }

    public int RetryCount { get; set; }

    public DateTime CreatedDate { get; set; }

    public DateTime? LastModifiedAt { get; set; }
}



