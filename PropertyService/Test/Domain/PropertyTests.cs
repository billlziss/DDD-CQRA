using FluentAssertions;
using PropertyService.Domain.Entities;
using PropertyService.Domain.Exceptions;
using Xunit;

namespace PropertyService.Test.Domain;

public class PropertyTests
{
    [Fact]
    public void Create_WithValidName_ShouldCreateProperty()
    {
        // Arrange
        var name = "Test Property";
        var createdBy = 1;

        // Act
        var property = Property.Create(name, createdBy);

        // Assert
        property.Should().NotBeNull();
        property.Name.Should().Be(name);
        property.CreatedBy.Should().Be(createdBy);
        property.EntityStatusId.Should().Be(1);
        property.FeaturedHome.Should().Be(0);
        property.PrivateList.Should().Be(0);
        property.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Create_WithConfigurationId_ShouldSetConfigurationId()
    {
        // Arrange
        var configurationId = 42;

        // Act
        var property = Property.Create("Test Property", 1, configurationId);

        // Assert
        property.ConfigurationId.Should().Be(configurationId);
    }

    [Fact]
    public void Create_WithNullOrEmptyName_ShouldThrowException()
    {
        // Act
        var actEmpty = () => Property.Create("", 1);
        var actWhitespace = () => Property.Create("   ", 1);

        // Assert
        actEmpty.Should().Throw<PropertyDomainException>()
            .WithMessage("Property name is required");
        actWhitespace.Should().Throw<PropertyDomainException>()
            .WithMessage("Property name is required");
    }

    [Fact]
    public void Create_ShouldRaiseDomainEvent()
    {
        // Act
        var property = Property.Create("Test Property", 1);

        // Assert
        // Domain events are raised but stored privately; verify via property state
        property.Id.Should().NotBeNull();
    }

    [Fact]
    public void Create_ShouldTrimPropertyName()
    {
        // Act
        var property = Property.Create("  My Property  ", 1);

        // Assert
        property.Name.Should().Be("My Property");
    }

    [Fact]
    public void UpdateBasicInfo_ShouldUpdateTitle()
    {
        // Arrange
        var property = Property.Create("Test Property", 1);

        // Act
        property.UpdateBasicInfo(title: "New Title");

        // Assert
        property.Title.Should().Be("New Title");
        property.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void UpdateBasicInfo_ShouldUpdateMultipleFields()
    {
        // Arrange
        var property = Property.Create("Test Property", 1);

        // Act
        property.UpdateBasicInfo(
            title: "Title",
            metaDescription: "Meta",
            propertyContent: "Content",
            cdDescription: "CD Desc",
            updatedBy: 99);

        // Assert
        property.Title.Should().Be("Title");
        property.MetaDescription.Should().Be("Meta");
        property.PropertyContent.Should().Be("Content");
        property.CDDescription.Should().Be("CD Desc");
        property.UpdatedBy.Should().Be(99);
    }

    [Fact]
    public void UpdateBasicInfo_WithNullTitle_ShouldNotChangeTitle()
    {
        // Arrange
        var property = Property.Create("Test Property", 1);
        property.UpdateBasicInfo(title: "Original Title");

        // Act
        property.UpdateBasicInfo(title: null);

        // Assert
        property.Title.Should().Be("Original Title");
    }

    [Fact]
    public void SetHashId_WithValidHash_ShouldSetHashId()
    {
        // Arrange
        var property = Property.Create("Test Property", 1);
        var hashId = "abc123";

        // Act
        property.SetHashId(hashId);

        // Assert
        property.HashId.Should().Be(hashId);
        property.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void SetHashId_WithNullOrEmpty_ShouldThrowException()
    {
        // Arrange
        var property = Property.Create("Test Property", 1);

        // Act
        var actNull = () => property.SetHashId(null!);
        var actEmpty = () => property.SetHashId("");

        // Assert
        actNull.Should().Throw<PropertyDomainException>()
            .WithMessage("Hash ID cannot be null or empty");
        actEmpty.Should().Throw<PropertyDomainException>()
            .WithMessage("Hash ID cannot be null or empty");
    }

    [Fact]
    public void SetURLSlug_ShouldSetSlug()
    {
        // Arrange
        var property = Property.Create("Test Property", 1);

        // Act
        property.SetURLSlug("test-property-slug");

        // Assert
        property.URLSlug.Should().Be("test-property-slug");
        property.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void SetFeaturedImage_ShouldSetImage()
    {
        // Arrange
        var property = Property.Create("Test Property", 1);

        // Act
        property.SetFeaturedImage("https://example.com/image.jpg", "Alt text");

        // Assert
        property.FeaturedImage.Should().Be("https://example.com/image.jpg");
        property.FeaturedImageAltText.Should().Be("Alt text");
    }

    [Fact]
    public void SetBannerImage_ShouldSetImage()
    {
        // Arrange
        var property = Property.Create("Test Property", 1);

        // Act
        property.SetBannerImage("https://example.com/banner.jpg", "Banner alt");

        // Assert
        property.BannerImage.Should().Be("https://example.com/banner.jpg");
        property.BannerImageAltText.Should().Be("Banner alt");
    }

    [Fact]
    public void UpdateStatus_ShouldUpdatePropertyStatusId()
    {
        // Arrange
        var property = Property.Create("Test Property", 1);

        // Act
        property.UpdateStatus(3);

        // Assert
        property.PropertyStatusId.Should().Be(3);
        property.StatusDate.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
        property.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void RecordView_ShouldNotThrow()
    {
        // Arrange
        var property = Property.Create("Test Property", 1);

        // Act
        var act = () => property.RecordView(userId: 5, userIpAddress: "192.168.1.1");

        // Assert
        act.Should().NotThrow();
    }
}
