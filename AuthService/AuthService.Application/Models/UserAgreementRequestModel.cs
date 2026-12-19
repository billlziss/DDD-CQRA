namespace AuthService.Application.Models;

/// <summary>
/// Request model for user agreement endpoint (datum_child_api compatibility).
/// </summary>
public sealed class UserAgreementRequestModel
{
    public int UserId { get; set; }
}
