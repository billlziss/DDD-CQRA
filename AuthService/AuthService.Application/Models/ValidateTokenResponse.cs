namespace AuthService.Application.Models;

/// <summary>
/// Response from token validation
/// </summary>
public class ValidateTokenResponse
{
    public bool IsValid { get; set; }
    public UserInfo? User { get; set; }
    public string? Error { get; set; }
}

