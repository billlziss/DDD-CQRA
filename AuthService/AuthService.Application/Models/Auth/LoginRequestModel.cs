namespace AuthService.Application.Models.Auth;

/// <summary>
/// Request model for user login.
/// This is the DTO that comes from the API layer.
/// </summary>
public sealed record LoginRequestModel(
    string Email,
    string Password,
    string? Fingerprint = null,
    string ApiContext = "parent",
    int? ConfigurationId = null,
    bool IsSocialLogin = false
);


