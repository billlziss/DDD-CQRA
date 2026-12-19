namespace AuthService.Application.Models.Auth;

/// <summary>
/// Request model for check email token endpoint (datum_child_api compatibility).
/// </summary>
public sealed class CheckEmailTokenRequestModel
{
    public string Token { get; set; } = string.Empty;
}
