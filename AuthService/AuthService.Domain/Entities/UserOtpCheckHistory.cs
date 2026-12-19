namespace AuthService.Domain.Entities;

/// <summary>
/// History record for OTP sends.
/// Maps to existing table: UserOtpCheckHistory.
/// </summary>
public class UserOtpCheckHistory
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public string? Ip { get; set; }

    public string Otp { get; set; } = string.Empty;

    public int Status { get; set; }

    public DateTime CreatedDate { get; set; }

    public DateTime? UpdatedDate { get; set; }
}



