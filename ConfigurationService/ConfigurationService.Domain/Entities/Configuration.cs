using ConfigurationService.Domain.Exceptions;
using ConfigurationService.Domain.ValueObjects;
using Datum.Shared.Domain;
using Datum.Shared.Domain.Abstractions;
using Datum.Shared.Domain.Auditing;

namespace ConfigurationService.Domain.Entities;

/// <summary>
/// Represents a tenant configuration entity for multi-tenant support.
/// Configuration is used to identify and validate tenant context via activation key and site URL.
///
/// Business Rules:
/// - ActivationKey is required and must be unique
/// - SiteUrl is required for tenant resolution
/// - Status determines if configuration is active (1) or inactive (0)
/// - Only active configurations can be used for authentication
/// - ExpiredDate can be used to enforce subscription expiration
///
/// </summary>
public sealed class Configuration : Entity<ConfigurationId>, IAggregateRoot, IAuditable
{
    public string SiteName { get; private set; } = string.Empty;
    public string SiteUrl { get; private set; } = string.Empty;
    public string ActivationKey { get; private set; } = string.Empty;
    public ConfigurationStatus Status { get; private set; } = ConfigurationStatus.Inactive;
    public DateTime ActiveDate { get; private set; }
    public DateTime? ExpiredDate { get; private set; }
    public int? AssociatedUserId { get; private set; }
    public bool IsParentSite { get; private set; }
    public bool? IsParentSiteSubscription { get; private set; }
    public bool? IsActiveChildPlugin { get; private set; }
    public string? FromEmail { get; private set; }
    public string? EmailSignature { get; private set; }

    // IAuditable implementation
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    // Legacy property for backward compatibility with existing schema
    public DateTime CreatedDate
    {
        get => CreatedAt;
        private set => CreatedAt = value;
    }

    // IAggregateRoot implementation (minimal - no events needed for now)
    public IReadOnlyCollection<IDomainEvent> DomainEvents => Array.Empty<IDomainEvent>();
    public void ClearDomainEvents() { }

    private Configuration() { } // EF Core parameterless constructor

    /// <summary>
    /// Creates a new Configuration with the specified parameters.
    /// </summary>
    public static Configuration Create(
        string siteName,
        string siteUrl,
        string activationKey,
        int? associatedUserId = null,
        bool isParentSite = false,
        bool? isParentSiteSubscription = null)
    {
        if (string.IsNullOrWhiteSpace(siteName))
            throw new ConfigurationDomainException("Site name is required");
        if (string.IsNullOrWhiteSpace(siteUrl))
            throw new ConfigurationDomainException("Site URL is required");
        if (string.IsNullOrWhiteSpace(activationKey))
            throw new ConfigurationDomainException("Activation key is required");

        var now = DateTime.UtcNow;

        return new Configuration
        {
            Id = ConfigurationId.Create(),
            SiteName = siteName.Trim(),
            SiteUrl = NormalizeSiteUrl(siteUrl),
            ActivationKey = NormalizeActivationKey(activationKey),
            Status = ConfigurationStatus.Active,
            ActiveDate = now,
            AssociatedUserId = associatedUserId,
            IsParentSite = isParentSite,
            IsParentSiteSubscription = isParentSiteSubscription,
            IsActiveChildPlugin = true,
            CreatedAt = now
        };
    }

    private void SetUpdatedAt()
    {
        UpdatedAt = DateTime.UtcNow;
    }

    #region Status Methods

    public bool IsActive => Status.IsActive;
    public bool IsInactive => Status.IsInactive;
    public bool CanBeUsed => Status.CanBeUsed && !IsExpired;
    public bool IsExpired => ExpiredDate.HasValue && DateTime.UtcNow > ExpiredDate.Value;

    public void EnsureCanBeUsed()
    {
        if (IsInactive)
            throw new ConfigurationDomainException("Configuration is inactive");
        if (IsExpired)
            throw new ConfigurationDomainException("Configuration has expired");
    }

    public void Activate()
    {
        if (IsActive)
            return;

        Status = ConfigurationStatus.Active;
        ActiveDate = DateTime.UtcNow;
        SetUpdatedAt();
    }

    public void Deactivate()
    {
        if (IsInactive)
            return;

        Status = ConfigurationStatus.Inactive;
        SetUpdatedAt();
    }

    public void SetExpiration(DateTime? expiredDate)
    {
        ExpiredDate = expiredDate;
        SetUpdatedAt();
    }

    #endregion

    #region Normalization Methods

    /// <summary>
    /// Normalizes a site URL for consistent comparison and storage.
    /// </summary>
    public static string NormalizeSiteUrl(string siteUrl)
    {
        return string.IsNullOrWhiteSpace(siteUrl)
            ? string.Empty
            : siteUrl.Trim().ToLowerInvariant();
    }

    /// <summary>
    /// Normalizes an activation key for consistent comparison and storage.
    /// </summary>
    public static string NormalizeActivationKey(string activationKey)
    {
        return string.IsNullOrWhiteSpace(activationKey)
            ? string.Empty
            : activationKey.Trim();
    }

    #endregion

    #region Validation Methods

    /// <summary>
    /// Validates if the provided activation key and site URL match this configuration.
    /// </summary>
    public bool ValidateCredentials(string activationKey, string siteUrl)
    {
        if (string.IsNullOrWhiteSpace(activationKey) || string.IsNullOrWhiteSpace(siteUrl))
            return false;

        return ActivationKey == NormalizeActivationKey(activationKey)
            && SiteUrl == NormalizeSiteUrl(siteUrl)
            && CanBeUsed;
    }

    /// <summary>
    /// Validates only the activation key matches this configuration.
    /// </summary>
    public bool ValidateActivationKey(string activationKey)
    {
        if (string.IsNullOrWhiteSpace(activationKey))
            return false;

        return ActivationKey == NormalizeActivationKey(activationKey) && CanBeUsed;
    }

    #endregion

    #region Update Methods

    public void UpdateSiteInfo(string siteName, string siteUrl)
    {
        if (string.IsNullOrWhiteSpace(siteName))
            throw new ConfigurationDomainException("Site name is required");
        if (string.IsNullOrWhiteSpace(siteUrl))
            throw new ConfigurationDomainException("Site URL is required");

        SiteName = siteName.Trim();
        SiteUrl = NormalizeSiteUrl(siteUrl);
        SetUpdatedAt();
    }

    public void RegenerateActivationKey(string newActivationKey)
    {
        if (string.IsNullOrWhiteSpace(newActivationKey))
            throw new ConfigurationDomainException("Activation key is required");

        ActivationKey = NormalizeActivationKey(newActivationKey);
        SetUpdatedAt();
    }

    public void SetAssociatedUser(int? userId)
    {
        AssociatedUserId = userId;
        SetUpdatedAt();
    }

    public void SetChildPluginStatus(bool isActive)
    {
        IsActiveChildPlugin = isActive;
        SetUpdatedAt();
    }

    /// <summary>
    /// Updates the ActiveDate to current UTC time.
    /// Used when configuration is activated or accessed.
    /// </summary>
    public void UpdateActiveDate()
    {
        ActiveDate = DateTime.UtcNow;
        SetUpdatedAt();
    }

    #endregion
}
