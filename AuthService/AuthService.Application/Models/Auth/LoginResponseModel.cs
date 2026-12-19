namespace AuthService.Application.Models.Auth;

/// <summary>
/// Login response model that includes tokens and user status flags.
/// Matches datum_api LoginResponseModel structure for backward compatibility.
/// </summary>
public class LoginResponseModel
{
    public TokenCreatedResult Tokens { get; set; } = null!;
    public bool IsNotNewUser { get; set; }
    public bool IsChildSiteSuccess { get; set; }
}


