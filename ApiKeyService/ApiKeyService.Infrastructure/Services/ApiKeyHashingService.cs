using ApiKeyService.Application.Services;
using ApiKeyService.Infrastructure.Settings;
using Datum.Shared.Caching;
using Konscious.Security.Cryptography;
using Microsoft.Extensions.Options;
using System.Security.Cryptography;
using System.Text;

namespace ApiKeyService.Infrastructure.Services;

/// <summary>
/// Service for hashing API keys using Argon2id.
/// Uses shared ICacheService for hash caching and throttles concurrent hashing operations.
/// </summary>
public class ApiKeyHashingService : IApiKeyHashingService, IDisposable
{
    private readonly ApiKeyConfig _config;
    private readonly ICacheService _cacheService;

    // Argon2id parameters (OWASP production standard)
    private const int MemorySize = 19456; // 19 MB (OWASP minimum)
    private const int Iterations = 2;
    private const int DegreeOfParallelism = 1;

    // Throttling: limit concurrent Argon2 operations (CPU-intensive)
    private readonly SemaphoreSlim _hashingSemaphore = new(20, 20);

    // Timeout for acquiring semaphore - prevents indefinite waits under high load
    private static readonly TimeSpan SemaphoreAcquireTimeout = TimeSpan.FromSeconds(30);

    private static readonly TimeSpan HashCacheExpiration = TimeSpan.FromMinutes(10);

    private volatile byte[]? _saltBytes;

    public ApiKeyHashingService(IOptions<ApiKeyConfig> config, ICacheService cacheService)
    {
        _config = config.Value;
        _cacheService = cacheService;

        if (string.IsNullOrWhiteSpace(_config.Salt))
        {
            throw new InvalidOperationException(
                "API key salt is not configured. Set 'ApiKeyConfig:Salt' via environment variable " +
                "(e.g., APIKEYCONFIG__SALT) or secure configuration. Do NOT use hardcoded values in source control.");
        }
    }

    public async Task<string> GetOrComputeHashAsync(string plaintextKey, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(plaintextKey))
        {
            throw new ArgumentException("Key cannot be null or empty", nameof(plaintextKey));
        }

        // Cache handles concurrent access - GetOrCreateAsync prevents duplicate computation
        var result = await _cacheService.GetOrCreateAsync<string>(
            plaintextKey,
            async _ => await ComputeHashWithThrottlingAsync(plaintextKey, ct),
            HashCacheExpiration,
            ct);

        return result!;
    }

    private async Task<string> ComputeHashWithThrottlingAsync(string key, CancellationToken ct)
    {
        // Use combined timeout: either the configured timeout or cancellation, whichever comes first
        using var timeoutCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        timeoutCts.CancelAfter(SemaphoreAcquireTimeout);

        bool acquired;
        try
        {
            acquired = await _hashingSemaphore.WaitAsync(SemaphoreAcquireTimeout, timeoutCts.Token);
        }
        catch (OperationCanceledException) when (!ct.IsCancellationRequested)
        {
            // Timeout occurred (not external cancellation)
            throw new TimeoutException(
                $"Unable to acquire hashing semaphore within {SemaphoreAcquireTimeout.TotalSeconds} seconds. " +
                "Service is under high load. Please retry later.");
        }

        if (!acquired)
        {
            throw new TimeoutException(
                $"Unable to acquire hashing semaphore within {SemaphoreAcquireTimeout.TotalSeconds} seconds. " +
                "Service is under high load. Please retry later.");
        }

        try
        {
            return ComputeHash(key);
        }
        finally
        {
            _hashingSemaphore.Release();
        }
    }

    public string GenerateSecureKey()
    {
        using var rng = RandomNumberGenerator.Create();
        
        var bytes = new byte[32]; // 256 bits
        rng.GetBytes(bytes);

        // Convert to base64url (URL-safe base64 without padding)
        var base64 = Convert.ToBase64String(bytes)
            .Replace("+", "-")
            .Replace("/", "_")
            .Replace("=", "");

        var keyPart = TruncateToMaxLength(base64, _config.KeyLength);
        return string.Concat(_config.KeyPrefix, keyPart);
    }

    private string ComputeHash(string plaintextKey)
    {
        var keyToHash = StripPrefix(plaintextKey, _config.KeyPrefix);

        var salt = GetSaltBytes();

        using (var argon2 = new Argon2id(Encoding.UTF8.GetBytes(keyToHash)))
        {
            argon2.Salt = salt;
            argon2.DegreeOfParallelism = DegreeOfParallelism;
            argon2.MemorySize = MemorySize;
            argon2.Iterations = Iterations;

            var hash = argon2.GetBytes(32);
            return Convert.ToBase64String(hash);
        }
    }

    private byte[] GetSaltBytes()
    {
        if (_saltBytes != null)
        {
            return _saltBytes;
        }

        _saltBytes = Encoding.UTF8.GetBytes(_config.Salt);
        return _saltBytes;
    }

    private static string TruncateToMaxLength(string value, int maxLength)
    {
        return value.Length > maxLength ? value.Substring(0, maxLength) : value;
    }

    private static string StripPrefix(string value, string prefix)
    {
        return value.StartsWith(prefix) ? value.Substring(prefix.Length) : value;
    }

    public void Dispose()
    {
        _hashingSemaphore?.Dispose();
    }
}
