using Microsoft.AspNetCore.Http;

namespace PropertyService.Infrastructure.Http;

/// <summary>
/// DelegatingHandler that forwards the current request's X-Correlation-ID header
/// to outgoing inter-service HTTP calls made from PropertyService.
/// Falls back silently if no HttpContext is available (e.g. background jobs).
/// </summary>
public class CorrelationIdDelegatingHandler : DelegatingHandler
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public CorrelationIdDelegatingHandler(IHttpContextAccessor httpContextAccessor)
        => _httpContextAccessor = httpContextAccessor;

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken ct)
    {
        var correlationId = _httpContextAccessor.HttpContext
            ?.Items["CorrelationId"]
            ?.ToString();

        if (!string.IsNullOrWhiteSpace(correlationId))
            request.Headers.TryAddWithoutValidation("X-Correlation-ID", correlationId);

        return base.SendAsync(request, ct);
    }
}
