namespace AuthService.Application.Configuration;

/// <summary>
/// JWT configuration matching datum_api's JwtConfig for strict sync.
/// </summary>
public class JwtConfig
{
    public const string SectionName = "Jwt";
    public const string KeyVaultSectionName = "Authentication";
    public const string KeyVaultJwtKey = "JwtKey";

    public string Issuer { get; set; } = "AuthService";
    public string Audience { get; set; } = "DatumApis";
    public string Key { get; set; } = string.Empty;
    public int AccessLifetime { get; set; } = 60;
    public int ClockSkew { get; set; } = 5;

    // AuthService-specific (not in datum_api)
    public int RefreshLifetimeDays { get; set; } = 30;
}

