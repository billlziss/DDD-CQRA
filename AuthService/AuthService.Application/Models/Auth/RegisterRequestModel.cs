namespace AuthService.Application.Models.Auth;

/// <summary>
/// Request model for user registration.
/// This is the DTO that comes from the API layer.
/// </summary>
public sealed record RegisterRequestModel(
    string Email,
    string Password,
    string? FirstName = null,
    string? LastName = null,
    int? ConfigurationId = null,
    bool IsParentSiteUser = true
);


