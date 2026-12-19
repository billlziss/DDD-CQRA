using FluentAssertions;
using PropertyService.Domain.Entities;
using Xunit;

namespace PropertyService.Test.Domain;

public class PropertyPageViewTests
{
    [Fact]
    public void Create_WithAllParameters_ShouldCreatePageView()
    {
        // Arrange
        var propertyId = 1;
        var userId = 2;
        var ipAddress = "192.168.1.1";
        var deviceType = 1; // Mobile
        var configurationId = 10;

        // Act
        var pageView = PropertyPageView.Create(propertyId, userId, ipAddress, deviceType, configurationId);

        // Assert
        pageView.Should().NotBeNull();
        pageView.PropertyId.Should().Be(propertyId);
        pageView.UserId.Should().Be(userId);
        pageView.UserIpAddress.Should().Be(ipAddress);
        pageView.DeviceType.Should().Be(deviceType);
        pageView.ConfigurationId.Should().Be(configurationId);
        pageView.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Create_WithMinimalParameters_ShouldCreatePageView()
    {
        // Act
        var pageView = PropertyPageView.Create(propertyId: 5);

        // Assert
        pageView.PropertyId.Should().Be(5);
        pageView.UserId.Should().BeNull();
        pageView.UserIpAddress.Should().BeNull();
        pageView.DeviceType.Should().Be(0); // Desktop default
        pageView.ConfigurationId.Should().BeNull();
    }

    [Fact]
    public void Create_WithDesktopDeviceType_ShouldDefaultToDesktop()
    {
        // Act
        var pageView = PropertyPageView.Create(1, deviceType: 0);

        // Assert
        pageView.DeviceType.Should().Be(0);
    }

    [Fact]
    public void Create_WithMobileDeviceType_ShouldSetMobile()
    {
        // Act
        var pageView = PropertyPageView.Create(1, deviceType: 1);

        // Assert
        pageView.DeviceType.Should().Be(1);
    }
}
