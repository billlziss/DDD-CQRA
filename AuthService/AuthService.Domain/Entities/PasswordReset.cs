namespace AuthService.Domain.Entities;

/// <summary>
/// Password reset / one-time password record.
/// Maps to existing datum_child_api table: PasswordResets.
/// </summary>
public class PasswordReset
{
    public int Id { get; set; }

    public int UserId { get; set; }

    public bool IsForgot { get; set; }

    /// <summary>
    /// Stores the timestamp when OTP was issued (legacy naming).
    /// The OTP is valid for a fixed window after this time (child_api: 30 minutes).
    /// </summary>
    public DateTime OneTimePasswordExpiryDate { get; set; }

    public string OneTimePassword { get; set; } = string.Empty;

    public int Attempt { get; set; }

    public int ResendAttempts { get; set; }

    /// <summary>
    /// Legacy token-based reset flow (used by /find/{token} in child_api).
    /// Nullable because not all flows use it.
    /// </summary>
    public string? Token { get; set; }

    public DateTime CreatedDate { get; set; }

    public DateTime? UpdatedDate { get; set; }
}



