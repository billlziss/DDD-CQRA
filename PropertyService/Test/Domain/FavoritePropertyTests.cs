using FluentAssertions;
using PropertyService.Domain.Entities;
using Xunit;

namespace PropertyService.Test.Domain;

public class FavoritePropertyTests
{
    [Fact]
    public void Create_WithValidParameters_ShouldCreateFavorite()
    {
        // Arrange
        var propertyId = 1;
        var userId = 2;
        var configurationId = 10;

        // Act
        var favorite = FavoriteProperty.Create(propertyId, userId, configurationId);

        // Assert
        favorite.Should().NotBeNull();
        favorite.PropertyId.Should().Be(propertyId);
        favorite.AdminId.Should().Be(userId);
        favorite.Favorite.Should().BeTrue();
        favorite.ConfigurationId.Should().Be(configurationId);
        favorite.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void Create_WithoutConfigurationId_ShouldHaveNullConfigurationId()
    {
        // Act
        var favorite = FavoriteProperty.Create(1, 2);

        // Assert
        favorite.ConfigurationId.Should().BeNull();
    }

    [Fact]
    public void Create_ShouldDefaultFavoriteToTrue()
    {
        // Act
        var favorite = FavoriteProperty.Create(1, 2);

        // Assert
        favorite.Favorite.Should().BeTrue();
    }

    [Fact]
    public void ToggleFavorite_FromTrue_ShouldSetFalse()
    {
        // Arrange
        var favorite = FavoriteProperty.Create(1, 2);
        favorite.Favorite.Should().BeTrue();

        // Act
        favorite.ToggleFavorite();

        // Assert
        favorite.Favorite.Should().BeFalse();
        favorite.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void ToggleFavorite_FromFalse_ShouldSetTrue()
    {
        // Arrange
        var favorite = FavoriteProperty.Create(1, 2);
        favorite.ToggleFavorite(); // now false

        // Act
        favorite.ToggleFavorite(); // back to true

        // Assert
        favorite.Favorite.Should().BeTrue();
    }

    [Fact]
    public void SetFavorite_ShouldSetSpecifiedValue()
    {
        // Arrange
        var favorite = FavoriteProperty.Create(1, 2);

        // Act
        favorite.SetFavorite(false);

        // Assert
        favorite.Favorite.Should().BeFalse();
        favorite.UpdatedAt.Should().NotBeNull();
    }

    [Fact]
    public void SetFavorite_ToTrue_ShouldSetTrue()
    {
        // Arrange
        var favorite = FavoriteProperty.Create(1, 2);
        favorite.SetFavorite(false);

        // Act
        favorite.SetFavorite(true);

        // Assert
        favorite.Favorite.Should().BeTrue();
    }
}
