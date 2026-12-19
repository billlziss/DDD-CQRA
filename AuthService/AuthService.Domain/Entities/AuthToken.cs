using System.ComponentModel.DataAnnotations.Schema;
using AuthService.Domain.Events;
using AuthService.Domain.Exceptions;
using AuthService.Domain.ValueObjects;
using Datum.Shared.Domain;
using Datum.Shared.Domain.Abstractions;
using Datum.Shared.Domain.Auditing;

namespace AuthService.Domain.Entities;

/// <summary>
/// Represents a refresh token entity within the User aggregate.
/// Auth tokens are used to manage user sessions and refresh token rotation.
///
/// Business Rules:
/// - RefreshToken is required
/// - ApiContext must be "parent", "child", or "dashboard"
/// - ExpiresAt must be in the future
/// - Cannot refresh a revoked token
/// - Cannot refresh an expired token
///
/// </summary>
public sealed class AuthToken : Entity<AuthTokenId>, IAuditable
{
    public int UserId { get; private set; }
    public string RefreshToken { get; private set; } = string.Empty;
    public string? Fingerprint { get; private set; }
    public ApiContext ApiContext { get; private set; } = ApiContext.Parent;
    public int? ConfigurationId { get; private set; }
    public DateTime? LastRefreshedAt { get; private set; }
    // Note: ExpiresAt is not persisted in database (doesn't exist in UserRefreshTokens table)
    // Expiration is calculated dynamically from LastRefreshedAt + RefreshLifetimeDays
    [NotMapped]
    public DateTime? ExpiresAt { get; private set; }
    public bool IsRevoked { get; private set; }

    // IAuditable implementation
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    // IHasDomainEvents implementation with domain events
    private readonly List<IDomainEvent> _domainEvents = new();
    public IReadOnlyCollection<IDomainEvent> DomainEvents => _domainEvents.AsReadOnly();
    public void ClearDomainEvents() => _domainEvents.Clear();
    private void AddDomainEvent(IDomainEvent domainEvent) => _domainEvents.Add(domainEvent);

    private AuthToken() { } // EF Core parameterless constructor

    /// <summary>
    /// Creates a new AuthToken with the specified parameters.
    /// </summary>
    public static AuthToken Create(
        int userId,
        string refreshToken,
        string? fingerprint,
        ApiContext apiContext,
        int? configurationId,
        int lifetimeDays)
    {
        if (userId <= 0)
            throw new AuthDomainException("UserId must be greater than 0");
        if (string.IsNullOrWhiteSpace(refreshToken))
            throw new AuthDomainException("RefreshToken is required");
        if (lifetimeDays <= 0)
            throw new AuthDomainException("Token lifetime must be greater than 0");
        if (apiContext == null)
            throw new AuthDomainException("ApiContext is required");

        var now = DateTime.UtcNow;

        return new AuthToken
        {
            Id = AuthTokenId.Create(),
            UserId = userId,
            RefreshToken = refreshToken,
            Fingerprint = fingerprint?.Trim(),
            ApiContext = apiContext,
            ConfigurationId = configurationId,
            CreatedAt = now,
            LastRefreshedAt = now,
            // Note: ExpiresAt is not persisted - expiration calculated from LastRefreshedAt + lifetimeDays
            // Setting it for in-memory use only
            ExpiresAt = now.AddDays(lifetimeDays),
            IsRevoked = false
        };
    }

    private void SetUpdatedAt()
    {
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Checks if the token is expired based on LastRefreshedAt + lifetimeDays.
    /// Since ExpiresAt is not persisted in database, expiration is calculated dynamically.
    /// </summary>
    public bool IsExpiredWithLifetime(int lifetimeDays)
    {
        // LastRefreshedAt should always be set (it's required in database)
        // If it's null, the token is invalid (should not happen for persisted tokens)
        if (!LastRefreshedAt.HasValue)
        {
            // For persisted tokens, LastRefreshedAt should always be set
            // If it's null, consider token expired/invalid
            return true;
        }

        // Calculate expiration: LastRefreshedAt + lifetimeDays (in days, not minutes/hours)
        var expirationTime = LastRefreshedAt.Value.AddDays(lifetimeDays);
        return DateTime.UtcNow > expirationTime;
    }

    /// <summary>
    /// Checks if the token is expired using in-memory ExpiresAt (if available).
    /// For persisted tokens, use IsExpiredWithLifetime instead.
    /// </summary>
    public bool IsExpired => ExpiresAt.HasValue && DateTime.UtcNow > ExpiresAt.Value;
    
    public bool IsValid => !IsRevoked && !IsExpired;

    /// <summary>
    /// Refreshes this token with a new refresh token value.
    /// Note: ExpiresAt is not persisted - expiration is calculated from LastRefreshedAt + lifetimeDays.
    /// </summary>
    public void Refresh(string newRefreshToken, int lifetimeDays)
    {
        if (IsRevoked)
            throw new AuthDomainException("Cannot refresh a revoked token");
        
        // Check expiration based on current LastRefreshedAt
        // LastRefreshedAt should always be set (it's required in database)
        if (!LastRefreshedAt.HasValue)
            throw new AuthDomainException("Cannot refresh token: LastRefreshedAt is missing");
        
        // Calculate expiration: LastRefreshedAt + lifetimeDays (in days, not minutes/hours)
        var expirationTime = LastRefreshedAt.Value.AddDays(lifetimeDays);
        if (DateTime.UtcNow > expirationTime)
            throw new AuthDomainException("Refresh token has expired");

        RefreshToken = newRefreshToken;
        LastRefreshedAt = DateTime.UtcNow; // Update to extend expiration window (sliding window)
        // Note: Don't set ExpiresAt - it's not persisted in database
        // Expiration is calculated dynamically from LastRefreshedAt + lifetimeDays
        SetUpdatedAt();
    }

    /// <summary>
    /// Revokes this token.
    /// </summary>
    public void Revoke(string reason = "User logout")
    {
        if (IsRevoked)
            return;

        IsRevoked = true;
        SetUpdatedAt();
        AddDomainEvent(new RefreshTokenRevokedEvent
        {
            TokenId = Id.Value,
            UserId = UserId,
            Reason = reason
        });
    }

    /// <summary>
    /// Checks if this token was refreshed recently (within throttle minutes).
    /// </summary>
    public bool CanBeThrottled(int throttleMinutes)
    {
        if (!LastRefreshedAt.HasValue)
            return false;

        return (DateTime.UtcNow - LastRefreshedAt.Value).TotalMinutes < throttleMinutes;
    }

    /// <summary>
    /// Checks if this token matches the specified fingerprint.
    /// If the token has a fingerprint configured, the provided fingerprint must match.
    /// If the token has no fingerprint, any fingerprint (including null) is accepted.
    /// </summary>
    public bool MatchesFingerprint(string? fingerprint)
    {
        // If token has no fingerprint stored, accept any fingerprint
        if (string.IsNullOrEmpty(Fingerprint))
            return true;

        // If token has a fingerprint, the provided one must match
        if (string.IsNullOrEmpty(fingerprint))
            return false;

        return string.Equals(Fingerprint, fingerprint, StringComparison.Ordinal);
    }

    /// <summary>
    /// Validates that the fingerprint matches and is in expected format.
    /// </summary>
    public static bool IsValidFingerprintFormat(string? fingerprint)
    {
        if (string.IsNullOrEmpty(fingerprint))
            return true; // Null/empty fingerprint is valid (optional)

        // Basic validation: reasonable length, no control characters
        return fingerprint.Length <= 255 &&
               fingerprint.Length >= 8 &&
               !fingerprint.Any(char.IsControl);
    }
}

