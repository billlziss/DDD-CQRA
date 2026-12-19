using PropertyService.Domain.ValueObjects;
using Datum.Shared.Domain.Abstractions;
using Datum.Shared.Domain.Auditing;

namespace PropertyService.Domain.Entities;

/// <summary>
/// Represents a property page view tracking record.
/// Maps to the OeplPropertyTracker table in datum_api database.
/// </summary>
public sealed class PropertyPageView : Entity<PropertyPageViewId>, IAuditable
{
    public int PropertyId { get; private set; }
    public int? UserId { get; private set; }
    public string? UserIpAddress { get; private set; }
    public int DeviceType { get; private set; } // 0 = Desktop, 1 = Mobile
    public int? ConfigurationId { get; private set; }

    // Audit
    public DateTime CreatedAt { get; private set; }
    public DateTime? UpdatedAt { get; private set; }

    private PropertyPageView() { } // EF Core

    public static PropertyPageView Create(
        int propertyId,
        int? userId = null,
        string? userIpAddress = null,
        int deviceType = 0,
        int? configurationId = null)
    {
        return new PropertyPageView
        {
            Id = PropertyPageViewId.Create(),
            PropertyId = propertyId,
            UserId = userId,
            UserIpAddress = userIpAddress,
            DeviceType = deviceType,
            ConfigurationId = configurationId,
            CreatedAt = DateTime.UtcNow
        };
    }
}

/// <summary>
/// Strongly-typed identifier for PropertyPageView.
/// </summary>
public sealed record PropertyPageViewId : StronglyTypedIntId
{
    private PropertyPageViewId(int value) : base(value) { }

    public static PropertyPageViewId From(int value)
    {
        if (value < 0)
            throw new ArgumentException("PropertyPageView ID cannot be negative", nameof(value));
        return new PropertyPageViewId(value);
    }

    public static PropertyPageViewId Create() => new PropertyPageViewId(0);
}
