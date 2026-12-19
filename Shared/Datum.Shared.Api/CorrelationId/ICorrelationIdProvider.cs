namespace Datum.Shared.Api.CorrelationId;

/// <summary>
/// Provides correlation ID for the current request scope.
/// Implemented as a scoped service to ensure proper lifecycle management.
/// </summary>
public interface ICorrelationIdProvider
{
    /// <summary>
    /// Gets the correlation ID for the current request.
    /// </summary>
    string CorrelationId { get; }

    /// <summary>
    /// Sets the correlation ID for the current request.
    /// Should only be called once per request (typically by middleware).
    /// </summary>
    void SetCorrelationId(string correlationId);
}

