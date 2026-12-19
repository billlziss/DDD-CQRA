using ContentService.Domain.Entities;
using FluentAssertions;
using Xunit;

namespace ContentService.Test.Domain;

public class NewsletterTests
{
    [Fact]
    public void Create_WithValidEmail_ShouldCreateNewsletter()
    {
        // Arrange
        var email = "user@example.com";

        // Act
        var newsletter = Newsletter.Create(email);

        // Assert
        newsletter.Should().NotBeNull();
        newsletter.Email.Should().Be(email);
        newsletter.UserId.Should().BeNull();
        newsletter.RequestIp.Should().BeNull();
        newsletter.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Create_ShouldNormalizeEmailToLowercase()
    {
        // Act
        var newsletter = Newsletter.Create("User@EXAMPLE.COM");

        // Assert
        newsletter.Email.Should().Be("user@example.com");
    }

    [Fact]
    public void Create_ShouldTrimEmailWhitespace()
    {
        // Act
        var newsletter = Newsletter.Create("  user@example.com  ");

        // Assert
        newsletter.Email.Should().Be("user@example.com");
    }

    [Fact]
    public void Create_WithUserId_ShouldSetUserId()
    {
        // Act
        var newsletter = Newsletter.Create("user@example.com", userId: 42);

        // Assert
        newsletter.UserId.Should().Be(42);
    }

    [Fact]
    public void Create_WithRequestIp_ShouldSetRequestIp()
    {
        // Act
        var newsletter = Newsletter.Create("user@example.com", requestIp: "192.168.1.1");

        // Assert
        newsletter.RequestIp.Should().Be("192.168.1.1");
    }

    [Fact]
    public void Create_ShouldSetAllTimestamps()
    {
        // Act
        var before = DateTime.UtcNow;
        var newsletter = Newsletter.Create("user@example.com");
        var after = DateTime.UtcNow;

        // Assert
        newsletter.CreatedAt.Should().BeOnOrAfter(before).And.BeOnOrBefore(after);
        newsletter.UpdatedAt.Should().BeOnOrAfter(before).And.BeOnOrBefore(after);
        newsletter.LastModifiedAt.Should().BeOnOrAfter(before).And.BeOnOrBefore(after);
    }
}
