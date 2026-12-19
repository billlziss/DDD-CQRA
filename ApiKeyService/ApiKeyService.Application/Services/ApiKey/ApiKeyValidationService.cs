using System.Text.RegularExpressions;
using ApiKeyService.Application.Models.Auth;
using ApiKeyService.Domain.Interfaces;
using Microsoft.Extensions.Logging;

// IApiKeyHashingService, IApiKeyUsageTracker, IApiKeyValidationCache are in this namespace

namespace ApiKeyService.Application.Services;

public sealed partial class ApiKeyValidationService : IApiKeyValidationService
{
    private readonly IApiKeyRepository _repository;
    private readonly IApiKeyHashingService _hashingService;
    private readonly IApiKeyValidationCache _validationCache;
    private readonly IApiKeyUsageTracker _usageTracker;
    private readonly ILogger<ApiKeyValidationService> _logger;

    // Validation constants - API keys are prefix (3) + base64url key (up to 64)
    private const int MinKeyLength = 10;
    private const int MaxKeyLength = 128;

    // API keys use base64url encoding: alphanumeric, hyphen, underscore
    [GeneratedRegex(@"^[A-Za-z0-9_-]+$", RegexOptions.Compiled)]
    private static partial Regex ApiKeyFormatRegex();

    public ApiKeyValidationService(
        IApiKeyRepository repository,
        IApiKeyHashingService hashingService,
        IApiKeyValidationCache validationCache,
        IApiKeyUsageTracker usageTracker,
        ILogger<ApiKeyValidationService> logger)
    {
        _repository = repository;
        _hashingService = hashingService;
        _validationCache = validationCache;
        _usageTracker = usageTracker;
        _logger = logger;
    }

    public async Task<Result<ApiKeyValidationResult>> ValidateAsync(string plaintextKey, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(plaintextKey))
        {
            return Result<ApiKeyValidationResult>.Failure("API key is required");
        }

        // Length validation - prevents DoS via extremely long inputs
        if (plaintextKey.Length < MinKeyLength || plaintextKey.Length > MaxKeyLength)
        {
            _logger.LogWarning("API key validation failed: Invalid key length {Length}", plaintextKey.Length);
            return Result<ApiKeyValidationResult>.Failure("Invalid API key");
        }

        // Format validation - API keys are base64url with optional prefix
        if (!ApiKeyFormatRegex().IsMatch(plaintextKey))
        {
            _logger.LogWarning("API key validation failed: Invalid key format");
            return Result<ApiKeyValidationResult>.Failure("Invalid API key");
        }

        var keyHash = await _hashingService.GetOrComputeHashAsync(plaintextKey, ct);

        // Check cache first
        if (_validationCache.TryGetValidationResult(keyHash, out var cachedResult))
        {
            if (cachedResult is { IsValid: true, IsExpired: false })
            {
                _usageTracker.QueueLastUsedUpdate(cachedResult.ApiKeyId);
                return Result<ApiKeyValidationResult>.Success(cachedResult);
            }
            _validationCache.Remove(keyHash);
        }

        // Lookup in database
        var apiKey = await _repository.GetByKeyHashAsync(keyHash, ct);

        if (apiKey == null)
        {
            _logger.LogWarning("API key validation failed: Key not found");
            return Result<ApiKeyValidationResult>.Failure("Invalid API key");
        }

        if (apiKey.IsRevoked)
        {
            _logger.LogWarning("API key validation failed: Key {ApiKeyId} is revoked", apiKey.Id.Value);
            return Result<ApiKeyValidationResult>.Failure("API key has been revoked");
        }

        if (apiKey.IsExpired)
        {
            _logger.LogWarning("API key validation failed: Key {ApiKeyId} is expired", apiKey.Id.Value);
            return Result<ApiKeyValidationResult>.Failure("API key has expired");
        }

        // Track usage
        _usageTracker.QueueLastUsedUpdate(apiKey.Id.Value);

        // Cache result
        var validationResult = new ApiKeyValidationResult
        {
            IsValid = true,
            UserId = apiKey.UserId.Value,
            Scopes = apiKey.Scopes.Select(s => s.Value).ToList(),
            ApiKeyId = apiKey.Id.Value,
            IsExpired = false
        };
        _validationCache.SetValidationResult(keyHash, apiKey.Id.Value, validationResult);

        _logger.LogDebug("API key validated: Key {ApiKeyId}, User {UserId}", apiKey.Id.Value, apiKey.UserId.Value);

        return Result<ApiKeyValidationResult>.Success(validationResult);
    }
}
