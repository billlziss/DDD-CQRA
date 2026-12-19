namespace AuthService.Application.Constants;

public static class AuthConstants
{
    // Claim names - MUST match datum_api Constants for backward compatibility
    // See: datum_api/Datum.Shared/Constants/Defaults.cs
    public const string IdClaimName = "id";
    public const string UsernameClaimName = "username";
    public const string RoleClaimName = "role";
    public const string EmailClaimName = "email";
    // datum_api uses lowercase "superauthorizedaccount" (not camelCase)
    public const string SuperAuthorizedAccountClaimName = "superauthorizedaccount";
    // datum_api uses "sessionconfigurationid" (with "session" prefix)
    public const string ConfigurationIdClaimName = "sessionconfigurationid";
    // datum_api uses "sessionisparentsiteuser" (with "session" prefix)
    public const string IsParentSiteUserClaimName = "sessionisparentsiteuser";
    // New claim for AuthService - not in datum_api (for multi-context support)
    public const string ApiContextClaimName = "apiContext";

    // API context values
    public const string ApiContextParent = "parent";
    public const string ApiContextChild = "child";
    public const string ApiContextDashboard = "dashboard";

    // Default values
    public const string DefaultSignupRole = "User";
    public const int DefaultRefreshTokenLength = 32; // Match datum_api: 32 bytes = 44 chars Base64
    public const int RefreshThrottleMinutes = 2;
    
    // Industry Role constants (from datum_api)
    public const int DashboardIndustryRoleId = 2; // DASHBOARDINDUSTRYROLEID

    // Error messages
    public const string InvalidTokenError = "Invalid token";
    public const string InvalidCredentialsError = "Invalid email or password";
    public const string UserNotFoundError = "User not found";
    public const string UserLockedError = "User account is locked";
    public const string UserDeletedError = "User account has been deleted";
    public const string TokenExpiredError = "Token has expired";
    public const string RefreshTokenInvalidError = "Refresh token is invalid or expired";
    public const string ConfigurationInactiveError = "Configuration is inactive or expired";
    public const string ConfigurationNotFoundError = "Configuration not found";
    public const string InvalidActivationKeyError = "Invalid activation key or site URL";
}

