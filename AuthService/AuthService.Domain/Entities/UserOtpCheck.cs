namespace AuthService.Domain.Entities;

/// <summary>
/// Mobile OTP tracking record.
/// Maps to existing table: UserOtpCheck.
/// </summary>
public class UserOtpCheck
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string? Ip { get; set; }

    public string Otp { get; set; } = string.Empty;

    public DateTime? OtpTime { get; set; }

    public DateTime? OtpLastSent { get; set; }

    public int OtpTries { get; set; }

    public int Status { get; set; }

    public int VerificationAttempts { get; set; }

    public DateTime CreatedDate { get; set; }

    public DateTime? UpdatedDate { get; set; }
}



