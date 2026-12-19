using ApiKeyService.Domain.Events;
using ApiKeyService.Domain.Exceptions;
using ApiKeyService.Domain.ValueObjects;
using Datum.Shared.Domain;
using Datum.Shared.Domain.Abstractions;
using Datum.Shared.Domain.Auditing;

namespace ApiKeyService.Domain.Entities;

/// <summary>
/// Represents an API key aggregate root.
/// API keys are used for programmatic access to the API with scope-based authorization.
///
/// Business Rules:
/// - Must have at least one scope
/// - Label is required (max 100 characters)
/// - Expiration date must be in the future
/// - Cannot be revoked twice
///
/// Domain Events:
/// - ApiKeyCreatedEvent - Raised when API key is created
/// - ApiKeyRevokedEvent - Raised when API key is revoked
/// </summary>
public sealed class ApiKey : AggregateRoot<ApiKeyId>, IAuditable
{
    /// <summary>
    /// ID of the user who owns this API key.
    /// </summary>
    public UserId UserId { get; private set; } = null!;

    /// <summary>
    /// Human-readable label for the API key (max 100 characters).
    /// </summary>
    public string Label { get; private set; } = string.Empty;

    /// <summary>
    /// Argon2id hash of the plaintext API key.
    /// Plaintext key is never stored - only shown once during creation.
    /// </summary>
    public string KeyHash { get; private set; } = string.Empty;

    private List<Scope> _scopes = new();

    /// <summary>
    /// List of scopes (permissions) granted to this API key.
    /// Format: "action:resource" (e.g., "read:properties", "write:users").
    /// </summary>
    public IReadOnlyList<Scope> Scopes => _scopes.AsReadOnly();

    // IAuditable implementation
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    /// <summary>
    /// When the API key expires (UTC). Null means no expiration.
    /// </summary>
    public DateTime? ExpiresAt { get; private set; }

    /// <summary>
    /// When the API key was last used (UTC). Null if never used.
    /// </summary>
    public DateTime? LastUsedAt { get; private set; }

    /// <summary>
    /// When the API key was revoked (UTC). Null if not revoked.
    /// </summary>
    public DateTime? RevokedAt { get; private set; }

    /// <summary>
    /// Username or identifier of who created the API key.
    /// </summary>
    public string CreatedBy { get; private set; } = string.Empty;

    /// <summary>
    /// Username or identifier of who revoked the API key. Null if not revoked.
    /// </summary>
    public string? RevokedBy { get; private set; }

    /// <summary>
    /// True if the API key has been revoked.
    /// </summary>
    public bool IsRevoked => RevokedAt.HasValue;

    /// <summary>
    /// True if the API key has expired (ExpiresAt is set and in the past).
    /// </summary>
    public bool IsExpired => ExpiresAt.HasValue && ExpiresAt.Value < DateTime.UtcNow;

    /// <summary>
    /// True if the API key is active (not revoked and not expired).
    /// </summary>
    public bool IsActive => !IsRevoked && !IsExpired;

    private ApiKey() { } // EF Core parameterless constructor

    private void SetUpdatedAt()
    {
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Creates a new API key with the specified parameters.
    /// Validates all business rules and raises ApiKeyCreatedEvent.
    /// </summary>
    public static ApiKey Create(
        UserId userId,
        string label,
        string keyHash,
        List<Scope> scopes,
        string createdBy,
        DateTime? expiresAt = null)
    {
        if (string.IsNullOrWhiteSpace(label))
            throw new ApiKeyDomainException("Label is required");
        if (label.Trim().Length > 100)
            throw new ApiKeyDomainException("Label cannot exceed 100 characters");
        if (string.IsNullOrWhiteSpace(keyHash))
            throw new ApiKeyDomainException("Key hash is required");
        if (scopes == null || !scopes.Any())
            throw new ApiKeyDomainException("At least one scope is required");
        
        // Domain invariant: Scopes must be unique (no duplicates)
        var distinctScopes = scopes.Distinct().ToList();
        if (distinctScopes.Count != scopes.Count)
            throw new ApiKeyDomainException("Duplicate scopes are not allowed. Each scope must be unique.");
        
        if (string.IsNullOrWhiteSpace(createdBy))
            throw new ApiKeyDomainException("CreatedBy is required");
        if (expiresAt.HasValue && expiresAt.Value < DateTime.UtcNow)
            throw new ApiKeyDomainException("ExpiresAt must be in the future");

        var apiKey = new ApiKey
        {
            Id = ApiKeyId.Create(),
            UserId = userId,
            Label = label.Trim(),
            KeyHash = keyHash,
            _scopes = distinctScopes, // Use distinct scopes to ensure no duplicates
            CreatedBy = createdBy,
            ExpiresAt = expiresAt,
            CreatedAt = DateTime.UtcNow
        };

        apiKey.AddDomainEvent(new ApiKeyCreatedEvent(apiKey.Id, apiKey.UserId, apiKey.Label));
        return apiKey;
    }

    /// <summary>
    /// Revokes this API key.
    /// </summary>
    public void Revoke(string revokedBy)
    {
        if (string.IsNullOrWhiteSpace(revokedBy))
            throw new ApiKeyDomainException("RevokedBy is required");
        if (IsRevoked)
            throw new ApiKeyDomainException("API key is already revoked");

        RevokedAt = DateTime.UtcNow;
        RevokedBy = revokedBy;
        SetUpdatedAt();
        AddDomainEvent(new ApiKeyRevokedEvent(Id, UserId, revokedBy));
    }

    /// <summary>
    /// Updates the last used timestamp for this API key.
    /// </summary>
    public void UpdateLastUsed(DateTime? timestamp = null)
    {
        var usedAt = timestamp ?? DateTime.UtcNow;
        LastUsedAt = usedAt;
        SetUpdatedAt();
        // Note: No domain event needed for usage tracking - handled directly in infrastructure
    }

    /// <summary>
    /// Creates a new API key as a rotation of an existing key.
    /// Raises ApiKeyRotatedEvent linking old and new keys.
    /// </summary>
    public static ApiKey CreateFromRotation(
        ApiKey existingKey,
        string newKeyHash,
        string rotatedBy)
    {
        if (existingKey == null)
            throw new ApiKeyDomainException("Existing key is required for rotation");
        if (string.IsNullOrWhiteSpace(newKeyHash))
            throw new ApiKeyDomainException("New key hash is required");
        if (string.IsNullOrWhiteSpace(rotatedBy))
            throw new ApiKeyDomainException("RotatedBy is required");

        var newKey = new ApiKey
        {
            Id = ApiKeyId.Create(),
            UserId = existingKey.UserId,
            Label = existingKey.Label,
            KeyHash = newKeyHash,
            _scopes = existingKey._scopes.ToList(),
            CreatedBy = rotatedBy,
            ExpiresAt = existingKey.ExpiresAt,
            CreatedAt = DateTime.UtcNow
        };

        newKey.AddDomainEvent(new ApiKeyRotatedEvent(existingKey.Id, newKey.Id, newKey.UserId));
        return newKey;
    }
}
