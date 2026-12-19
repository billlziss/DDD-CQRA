namespace AuthService.Application.Models.Auth;

/// <summary>
/// Request model for refreshing authentication tokens.
/// This is the DTO that comes from the API layer.
/// </summary>
public sealed record RefreshTokenRequestModel(
    string RefreshToken,
    string AccessToken,
    string? Fingerprint = null
);


