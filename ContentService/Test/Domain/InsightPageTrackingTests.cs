using ContentService.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace ContentService.Test.Domain;

public class InsightPageTrackingTests
{
    [Fact]
    public void Create_WithAllParameters_ShouldCreateTracking()
    {
        // Arrange
        var insightId = 10;
        var userId = 5;
        var userIp = "192.168.0.1";
        var configurationId = 3;
        var hostedConfigurationId = 7;

        // Act
        var tracking = InsightPageTracking.Create(
            insightId, userId, userIp, browseFromMobile: true,
            configurationId, hostedConfigurationId);

        // Assert
        tracking.Should().NotBeNull();
        tracking.InsightId.Should().Be(insightId);
        tracking.UserId.Should().Be(userId);
        tracking.UserIP.Should().Be(userIp);
        tracking.BrowseFromMobile.Should().BeTrue();
        tracking.ConfigurationId.Should().Be(configurationId);
        tracking.HostedConfigurationId.Should().Be(hostedConfigurationId);
        tracking.DateEntered.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Create_WithNullUserId_ShouldSetNullUserId()
    {
        // Act
        var tracking = InsightPageTracking.Create(10, null, null, null, null, null);

        // Assert
        tracking.UserId.Should().BeNull();
        tracking.UserIP.Should().BeNull();
        tracking.BrowseFromMobile.Should().BeNull();
    }

    [Fact]
    public void Create_WithMobileDevice_ShouldSetBrowseFromMobileTrue()
    {
        // Act
        var tracking = InsightPageTracking.Create(10, null, null, browseFromMobile: true, null, null);

        // Assert
        tracking.BrowseFromMobile.Should().BeTrue();
    }

    [Fact]
    public void Create_WithDesktopDevice_ShouldSetBrowseFromMobileFalse()
    {
        // Act
        var tracking = InsightPageTracking.Create(10, null, null, browseFromMobile: false, null, null);

        // Assert
        tracking.BrowseFromMobile.Should().BeFalse();
    }

    [Fact]
    public void Create_ShouldSetDateEntered()
    {
        // Arrange
        var before = DateTime.UtcNow;

        // Act
        var tracking = InsightPageTracking.Create(1, null, null, null, null, null);
        var after = DateTime.UtcNow;

        // Assert
        tracking.DateEntered.Should().BeOnOrAfter(before).And.BeOnOrBefore(after);
        tracking.LastModifiedAt.Should().BeOnOrAfter(before).And.BeOnOrBefore(after);
    }
}
