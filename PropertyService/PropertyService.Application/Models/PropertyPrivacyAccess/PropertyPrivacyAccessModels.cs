namespace PropertyService.Application.Models.PropertyPrivacyAccess;

/// <summary>
/// Request model for checking property privacy page access.
/// </summary>
public class CheckPropertyPrivacyAccessRequest
{
    public int PropertyId { get; set; }
    public bool IsRequest { get; set; }
    public string? UserIp { get; set; }
}

/// <summary>
/// Response model for property privacy page access check.
/// </summary>
public class PropertyPrivacyAccessResponse
{
    public string Type { get; set; } = string.Empty;
}
