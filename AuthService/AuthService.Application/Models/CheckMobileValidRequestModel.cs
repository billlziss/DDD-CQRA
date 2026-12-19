namespace AuthService.Application.Models;

/// <summary>
/// Request model for check mobile valid endpoint (datum_child_api compatibility).
/// </summary>
public sealed class CheckMobileValidRequestModel
{
    public string CellPhone { get; set; } = string.Empty;
}
