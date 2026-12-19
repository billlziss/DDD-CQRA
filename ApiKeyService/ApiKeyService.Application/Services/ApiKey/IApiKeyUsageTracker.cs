namespace ApiKeyService.Application.Services;

/// <summary>
/// Abstraction for tracking API key usage.
/// This is an infrastructure concern (background processing) defined in the Application layer
/// so that both Application and Infrastructure can depend on it.
/// </summary>
public interface IApiKeyUsageTracker
{
    /// <summary>
    /// Queues an update for the API key's last used timestamp.
    /// Updates are batched and processed in the background to avoid impacting request latency.
    /// </summary>
    void QueueLastUsedUpdate(int apiKeyId);
}
