namespace AuthService.Application.Models.Auth;

/// <summary>
/// Request model for change email endpoint (datum_child_api compatibility).
/// </summary>
public sealed class ChangeEmailRequestModel
{
    public int UserId { get; set; }
    public string Email { get; set; } = string.Empty;
    public string? DatumPasswordH { get; set; }
    public string? DatumConfirmPassH { get; set; }
}
