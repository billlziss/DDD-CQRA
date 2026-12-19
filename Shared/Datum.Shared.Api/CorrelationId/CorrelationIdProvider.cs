namespace Datum.Shared.Api.CorrelationId;

/// <summary>
/// Scoped service that holds the correlation ID for the current request.
/// Registered as Scoped to ensure one instance per request.
/// </summary>
public class CorrelationIdProvider : ICorrelationIdProvider
{
    private string _correlationId = string.Empty;

    /// <summary>
    /// Gets the correlation ID for the current request.
    /// </summary>
    public string CorrelationId
    {
        get
        {
            if (string.IsNullOrWhiteSpace(_correlationId))
            {
                // Fallback: Generate new if not set
                _correlationId = Guid.NewGuid().ToString();
            }
            return _correlationId;
        }
    }

    /// <summary>
    /// Sets the correlation ID for the current request.
    /// Should only be called once per request by the middleware.
    /// </summary>
    public void SetCorrelationId(string correlationId)
    {
        if (string.IsNullOrWhiteSpace(correlationId))
        {
            throw new ArgumentException("Correlation ID cannot be null or empty", nameof(correlationId));
        }

        _correlationId = correlationId;
    }
}

