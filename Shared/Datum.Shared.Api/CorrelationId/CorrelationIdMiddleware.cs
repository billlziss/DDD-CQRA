using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Diagnostics;

namespace Datum.Shared.Api.CorrelationId;

/// <summary>
/// Vendor-agnostic middleware to capture APIM Correlation ID.
/// Can be reused across all projects (Dashboard, Marketplace, etc.)
/// </summary>
public class CorrelationIdMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<CorrelationIdMiddleware> _logger;

    public CorrelationIdMiddleware(RequestDelegate next, ILogger<CorrelationIdMiddleware> logger)
    {
        _next = next ?? throw new ArgumentNullException(nameof(next));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
    }

    public async Task InvokeAsync(
        HttpContext context,
        ICorrelationIdProvider correlationIdProvider)
    {
        if (context == null) throw new ArgumentNullException(nameof(context));

        // Extract correlation ID from request headers
        string correlationId = ExtractCorrelationId(context);

        // Set in scoped service (proper DI, not service locator)
        correlationIdProvider.SetCorrelationId(correlationId);

        // Add to response headers for client tracking
        if (!context.Response.HasStarted)
        {
            context.Response.Headers[CorrelationIdConstants.ResponseCorrelationIdHeader] = correlationId;
        }

        // Add to OpenTelemetry Activity for distributed tracing
        var activity = Activity.Current;
        if (activity != null)
        {
            // Add as tag (appears in traces as attribute)
            activity.SetTag("correlation.id", correlationId);

            // Add as baggage (propagates to downstream services)
            activity.SetBaggage("correlation.id", correlationId);
        }

        // Add to HttpContext.Items for easy access throughout request
        context.Items[CorrelationIdConstants.CorrelationIdKey] = correlationId;

        // Add to logger scope for all logs in this request
        using (_logger.BeginScope(new { CorrelationId = correlationId }))
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                // Log with correlation ID before re-throwing
                _logger.LogError(ex, "Unhandled exception in request with CorrelationId: {CorrelationId}", correlationId);
                throw;
            }
        }
    }

    /// <summary>
    /// Extracts correlation ID from APIM request headers or generates a new one.
    /// </summary>
    private string ExtractCorrelationId(HttpContext context)
    {
        // Try to get correlation ID from APIM headers (in priority order)
        foreach (var headerName in CorrelationIdConstants.CorrelationIdHeaders)
        {
            if (context.Request.Headers.TryGetValue(headerName, out var correlationId) &&
                !string.IsNullOrWhiteSpace(correlationId))
            {
                var id = correlationId.ToString();
                _logger.LogDebug("CorrelationId extracted from header {HeaderName}: {CorrelationId}",
                    headerName, id);
                return id;
            }
        }

        // If no correlation ID from APIM, generate a new one
        var newCorrelationId = Guid.NewGuid().ToString();
        _logger.LogDebug("No CorrelationId in request headers, generated new: {CorrelationId}", newCorrelationId);
        return newCorrelationId;
    }
}

/// <summary>
/// Extension methods for adding CorrelationIdMiddleware to the pipeline.
/// </summary>
public static class CorrelationIdMiddlewareExtensions
{
    /// <summary>
    /// Adds CorrelationIdMiddleware to the application pipeline.
    /// IMPORTANT: Should be added early in the pipeline to ensure all subsequent operations have access to correlation ID.
    /// </summary>
    public static IApplicationBuilder UseCorrelationId(this IApplicationBuilder builder)
    {
        if (builder == null) throw new ArgumentNullException(nameof(builder));
        return builder.UseMiddleware<CorrelationIdMiddleware>();
    }
}

