namespace ConfigurationService.Application.Caching;

/// <summary>
/// Centralised cache key helpers shared between TenantResolutionService and command handlers.
/// Keeping the key format in one place ensures handlers can correctly evict entries written by the service.
/// </summary>
internal static class ConfigurationCacheKeys
{
    internal static string ByCombo(string normalizedKey, string normalizedUrl)
        => $"cfg:combo:{normalizedKey}:{normalizedUrl}";

    internal static string ByActivationKey(string normalizedKey)
        => $"cfg:key:{normalizedKey}";

    internal static string ById(int id)
        => $"cfg:id:{id}";
}
