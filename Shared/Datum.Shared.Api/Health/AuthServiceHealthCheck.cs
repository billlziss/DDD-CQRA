using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Datum.Shared.Api.Health;

/// <summary>
/// Health check that verifies AuthService is reachable.
/// Reports Degraded (not Unhealthy) so a single broken dependency doesn't
/// take the service out of the load balancer rotation entirely.
/// </summary>
public class AuthServiceHealthCheck : IHealthCheck
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly string _healthUrl;

    public AuthServiceHealthCheck(IHttpClientFactory httpClientFactory, IConfiguration configuration)
    {
        _httpClientFactory = httpClientFactory;
        var baseUrl = configuration["Microservices:AuthService:BaseUrl"]?.TrimEnd('/') ?? "";
        _healthUrl = string.IsNullOrEmpty(baseUrl) ? "" : $"{baseUrl}/health";
    }

    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext ctx,
        CancellationToken ct = default)
    {
        if (string.IsNullOrEmpty(_healthUrl))
            return HealthCheckResult.Degraded("AuthService base URL not configured");

        try
        {
            var client = _httpClientFactory.CreateClient();
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(ct);
            cts.CancelAfter(TimeSpan.FromSeconds(5));
            var response = await client.GetAsync(_healthUrl, cts.Token);
            return response.IsSuccessStatusCode
                ? HealthCheckResult.Healthy()
                : HealthCheckResult.Degraded($"AuthService returned {(int)response.StatusCode}");
        }
        catch (Exception ex)
        {
            return HealthCheckResult.Unhealthy(ex.Message);
        }
    }
}
