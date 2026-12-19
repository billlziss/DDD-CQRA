using ApiKeyService.Application.Services;
using ApiKeyService.Domain.Interfaces;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;

namespace ApiKeyService.Infrastructure.Services;

public class ApiKeyUsageTracker : IApiKeyUsageTracker, IDisposable
{
    private readonly ILogger<ApiKeyUsageTracker> _logger;
    private readonly IServiceProvider _serviceProvider;

    private readonly ConcurrentDictionary<int, DateTime> _lastUsedBatch = new();
    private readonly SemaphoreSlim _flushLock = new(1, 1);
    private DateTime _lastFlushTime = DateTime.UtcNow;
    private int _consecutiveFailures;

    private const int BatchFlushIntervalSeconds = 10;
    private const int BatchFlushThreshold = 100;
    private const int MaxBatchSize = 10000;
    private const int MaxRetries = 3;
    private const int MaxConsecutiveFailures = 5;

    public ApiKeyUsageTracker(
        ILogger<ApiKeyUsageTracker> logger,
        IServiceProvider serviceProvider)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
    }

    public void QueueLastUsedUpdate(int apiKeyId)
    {
        // Circuit breaker: if too many consecutive failures, skip processing
        if (_consecutiveFailures >= MaxConsecutiveFailures)
        {
            // Only log occasionally to avoid log spam
            if (_lastUsedBatch.Count % 1000 == 0)
            {
                _logger.LogWarning("Usage tracker circuit breaker open after {Failures} consecutive failures", _consecutiveFailures);
            }
            return;
        }

        // Prevent unbounded growth
        if (_lastUsedBatch.Count >= MaxBatchSize)
        {
            _logger.LogWarning("LastUsedAt batch at max capacity ({MaxSize}), dropping oldest entries", MaxBatchSize);
            var toRemove = _lastUsedBatch.OrderBy(x => x.Value).Take(MaxBatchSize / 10).ToList();
            foreach (var item in toRemove)
            {
                _lastUsedBatch.TryRemove(item.Key, out _);
            }
        }

        _lastUsedBatch[apiKeyId] = DateTime.UtcNow;

        var shouldFlush = _lastUsedBatch.Count >= BatchFlushThreshold ||
                          (DateTime.UtcNow - _lastFlushTime).TotalSeconds >= BatchFlushIntervalSeconds;

        if (shouldFlush)
        {
            _ = FlushWithRetryAsync();
        }
    }

    private async Task FlushWithRetryAsync()
    {
        if (!await _flushLock.WaitAsync(0))
        {
            return;
        }

        try
        {
            if (_lastUsedBatch.IsEmpty)
            {
                return;
            }

            // Snapshot the batch (don't clear yet - only clear on success)
            var batch = _lastUsedBatch.ToArray();
            var updates = batch.ToDictionary(x => x.Key, x => x.Value);

            var success = false;
            for (int attempt = 1; attempt <= MaxRetries && !success; attempt++)
            {
                try
                {
                    var scopeFactory = _serviceProvider.GetRequiredService<IServiceScopeFactory>();
                    using var scope = scopeFactory.CreateScope();
                    var repository = scope.ServiceProvider.GetRequiredService<IApiKeyRepository>();

                    await repository.BulkUpdateLastUsedAsync(updates);
                    success = true;

                    // Reset circuit breaker on success
                    Interlocked.Exchange(ref _consecutiveFailures, 0);
                }
                catch (Exception ex) when (attempt < MaxRetries)
                {
                    var delay = TimeSpan.FromMilliseconds(100 * Math.Pow(2, attempt));
                    _logger.LogWarning(ex, "Flush attempt {Attempt}/{MaxRetries} failed, retrying in {Delay}ms",
                        attempt, MaxRetries, delay.TotalMilliseconds);
                    await Task.Delay(delay);
                }
            }

            if (success)
            {
                // Only clear successfully persisted items
                foreach (var item in batch)
                {
                    _lastUsedBatch.TryRemove(item.Key, out _);
                }
                _lastFlushTime = DateTime.UtcNow;
                _logger.LogDebug("Flushed {Count} LastUsedAt updates", batch.Length);
            }
            else
            {
                Interlocked.Increment(ref _consecutiveFailures);
                _logger.LogError("Failed to flush LastUsedAt batch after {MaxRetries} attempts. Consecutive failures: {Failures}",
                    MaxRetries, _consecutiveFailures);
            }
        }
        finally
        {
            _flushLock.Release();
        }
    }

    public void Dispose()
    {
        _flushLock?.Dispose();
    }
}
