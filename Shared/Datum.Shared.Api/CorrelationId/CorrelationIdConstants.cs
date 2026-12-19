namespace Datum.Shared.Api.CorrelationId;

/// <summary>
/// Constants for correlation ID handling.
/// </summary>
public static class CorrelationIdConstants
{
    /// <summary>
    /// Key used to store correlation ID in HttpContext.Items.
    /// </summary>
    public const string CorrelationIdKey = "CorrelationId";

    /// <summary>
    /// HTTP header names that may contain correlation IDs from APIM or other sources.
    /// Ordered by priority (first match wins).
    /// </summary>
    public static readonly string[] CorrelationIdHeaders = new[]
    {
        "X-Correlation-ID",           // Standard W3C header
        "X-Request-ID",               // Alternative standard
        "Request-Id",                 // Azure APIM default
        "X-Ms-Request-Id",            // Microsoft services
        "Correlation-Context"         // W3C correlation context
    };

    /// <summary>
    /// Response header name for correlation ID.
    /// </summary>
    public const string ResponseCorrelationIdHeader = "X-Correlation-ID";
}

