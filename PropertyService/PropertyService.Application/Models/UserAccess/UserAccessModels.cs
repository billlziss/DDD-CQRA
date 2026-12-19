namespace PropertyService.Application.Models.UserAccess;

/// <summary>
/// Request model for checking user page access.
/// </summary>
public class CheckUserPageAccessRequest
{
    public bool IsRequest { get; set; }
}

/// <summary>
/// Response model for user page access check.
/// </summary>
public class UserPageAccessResponse
{
    public string Type { get; set; } = string.Empty;
}
