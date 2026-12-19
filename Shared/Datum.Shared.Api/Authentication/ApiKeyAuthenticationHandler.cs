using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Security.Claims;
using System.Text.Encodings.Web;

namespace Datum.Shared.Api.Authentication;

/// <summary>
/// ASP.NET Core authentication handler for API Key authentication.
/// Uses IApiKeyValidator to validate API keys, allowing flexible validation strategies.
/// </summary>
public class ApiKeyAuthenticationHandler : AuthenticationHandler<ApiKeyAuthenticationOptions>
{
    private readonly IApiKeyValidator _validator;
    private const string ApiKeyHeaderName = "X-API-Key";
    private const string AuthorizationHeaderName = "Authorization";
    private const string ApiKeySchemePrefix = "ApiKey ";

    public ApiKeyAuthenticationHandler(
        IOptionsMonitor<ApiKeyAuthenticationOptions> options,
        ILoggerFactory logger,
        UrlEncoder encoder,
        IApiKeyValidator validator)
        : base(options, logger, encoder)
    {
        _validator = validator;
    }

    protected override async Task<AuthenticateResult> HandleAuthenticateAsync()
    {
        var apiKey = ExtractApiKeyFromHeaders();

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            return AuthenticateResult.NoResult();
        }

        try
        {
            var validationResult = await _validator.ValidateAsync(apiKey, Context.RequestAborted);

            if (!validationResult.IsValid)
            {
                Logger.LogWarning("API key validation failed: {ErrorMessage}", validationResult.Error ?? "Invalid API key");
                return AuthenticateResult.Fail(validationResult.Error ?? "Invalid API key");
            }

            // Create claims principal
            var claims = new List<Claim>
            {
                new Claim("UserId", validationResult.UserId?.ToString() ?? string.Empty),
                new Claim(ClaimTypes.NameIdentifier, validationResult.UserId?.ToString() ?? string.Empty),
                new Claim("ApiKeyId", validationResult.ApiKeyId.ToString()),
                new Claim("AuthenticationType", "ApiKey")
            };

            // Add scope claims
            if (validationResult.Scopes != null && validationResult.Scopes.Any())
            {
                foreach (var scope in validationResult.Scopes)
                {
                    claims.Add(new Claim("scope", scope));
                }
            }

            var identity = new ClaimsIdentity(claims, ApiKeyAuthenticationOptions.DefaultScheme);
            var principal = new ClaimsPrincipal(identity);
            var ticket = new AuthenticationTicket(principal, ApiKeyAuthenticationOptions.DefaultScheme);

            Logger.LogDebug("API key authentication successful for user {UserId}", validationResult.UserId);

            return AuthenticateResult.Success(ticket);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error during API key authentication");
            return AuthenticateResult.Fail("An error occurred during authentication");
        }
    }

    protected override async Task HandleChallengeAsync(AuthenticationProperties properties)
    {
        Response.Headers["WWW-Authenticate"] = $"{Scheme.Name} realm=\"{Options.Realm}\"";
        await base.HandleChallengeAsync(properties);
    }

    private string? ExtractApiKeyFromHeaders()
    {
        // Try X-API-Key header first
        if (Request.Headers.TryGetValue(ApiKeyHeaderName, out var apiKeyHeaderValue))
        {
            return apiKeyHeaderValue.FirstOrDefault();
        }

        // Try Authorization header with ApiKey scheme
        if (Request.Headers.TryGetValue(AuthorizationHeaderName, out var authHeaderValue))
        {
            var authHeader = authHeaderValue.FirstOrDefault();
            if (!string.IsNullOrWhiteSpace(authHeader) &&
                authHeader.StartsWith(ApiKeySchemePrefix, StringComparison.OrdinalIgnoreCase))
            {
                return authHeader.Substring(ApiKeySchemePrefix.Length).Trim();
            }
        }

        return null;
    }
}

/// <summary>
/// Options for API Key authentication.
/// </summary>
public class ApiKeyAuthenticationOptions : AuthenticationSchemeOptions
{
    public const string DefaultScheme = "ApiKey";
    public string Scheme => DefaultScheme;
    public string Realm { get; set; } = "API";
}

/// <summary>
/// Extension methods for adding API Key authentication.
/// </summary>
public static class ApiKeyAuthenticationExtensions
{
    public static AuthenticationBuilder AddApiKey(
        this AuthenticationBuilder builder,
        Action<ApiKeyAuthenticationOptions>? configureOptions = null)
    {
        return builder.AddScheme<ApiKeyAuthenticationOptions, ApiKeyAuthenticationHandler>(
            ApiKeyAuthenticationOptions.DefaultScheme,
            configureOptions);
    }
}
