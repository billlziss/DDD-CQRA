namespace AuthService.Application.Models.Auth;

/// <summary>
/// Request model for user login by ID endpoint (datum_child_api compatibility).
/// </summary>
public sealed class UserLoginByIdRequestModel
{
    public int Id { get; set; }
    public string? UserIp { get; set; }
    public string? UserAgent { get; set; }
}
