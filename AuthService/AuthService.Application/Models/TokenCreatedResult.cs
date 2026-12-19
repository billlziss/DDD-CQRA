namespace AuthService.Application.Models;

/// <summary>
/// Minimal result returned from Login and RefreshToken commands.
/// Per CQRS, commands should return minimal data - only the generated tokens.
/// Use GetCurrentUser query to retrieve user information.
/// </summary>
public class TokenCreatedResult
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public string TokenType { get; set; } = "Bearer";
    public DateTime ExpiresAt { get; set; }
}

