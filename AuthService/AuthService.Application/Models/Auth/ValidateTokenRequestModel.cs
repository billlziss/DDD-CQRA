using System.Text.Json.Serialization;

namespace AuthService.Application.Models.Auth;

/// <summary>
/// Request model for validating an access token.
/// This is the DTO that comes from the API layer.
/// </summary>
public sealed class ValidateTokenRequestModel
{
    [JsonPropertyName("accessToken")]
    public string AccessToken { get; set; } = string.Empty;
}


