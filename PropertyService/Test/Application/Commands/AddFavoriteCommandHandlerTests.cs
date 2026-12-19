using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using PropertyService.Application.Commands.Property;
using PropertyService.Domain.Entities;
using PropertyService.Domain.Interfaces;
using PropertyService.Domain.ValueObjects;
using Xunit;

namespace PropertyService.Test.Application.Commands;

public class AddFavoriteCommandHandlerTests
{
    private readonly Mock<IPropertyRepository> _propertyRepositoryMock;
    private readonly Mock<IFavoritePropertyRepository> _favoriteRepositoryMock;
    private readonly AddFavoriteCommandHandler _handler;

    public AddFavoriteCommandHandlerTests()
    {
        _propertyRepositoryMock = new Mock<IPropertyRepository>();
        _favoriteRepositoryMock = new Mock<IFavoritePropertyRepository>();

        _handler = new AddFavoriteCommandHandler(
            _propertyRepositoryMock.Object,
            _favoriteRepositoryMock.Object,
            Mock.Of<ILogger<AddFavoriteCommandHandler>>());
    }

    [Fact]
    public async Task Handle_WhenPropertyNotFound_ShouldReturnNotFound()
    {
        // Arrange
        var command = new AddFavoriteCommand { PropertyId = 99, UserId = 1 };

        _propertyRepositoryMock
            .Setup(x => x.GetByIdAsync(It.IsAny<PropertyId>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Property?)null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeFalse();
        result.Error.Should().Contain("not found");
    }

    [Fact]
    public async Task Handle_WhenNoExistingFavorite_ShouldCreateAndReturnTrue()
    {
        // Arrange
        var command = new AddFavoriteCommand { PropertyId = 1, UserId = 2, ConfigurationId = 10 };
        var property = Property.Create("Test Property", 1);

        _propertyRepositoryMock
            .Setup(x => x.GetByIdAsync(It.IsAny<PropertyId>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(property);

        _favoriteRepositoryMock
            .Setup(x => x.GetByUserAndPropertyAsync(command.UserId, command.PropertyId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((FavoriteProperty?)null);

        _favoriteRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<FavoriteProperty>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Data.Should().BeTrue();
        _favoriteRepositoryMock.Verify(x => x.AddAsync(It.IsAny<FavoriteProperty>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenExistingFavoriteIsTrue_ShouldToggleToFalse()
    {
        // Arrange
        var command = new AddFavoriteCommand { PropertyId = 1, UserId = 2 };
        var property = Property.Create("Test Property", 1);
        var existingFavorite = FavoriteProperty.Create(1, 2); // Favorite = true

        _propertyRepositoryMock
            .Setup(x => x.GetByIdAsync(It.IsAny<PropertyId>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(property);

        _favoriteRepositoryMock
            .Setup(x => x.GetByUserAndPropertyAsync(command.UserId, command.PropertyId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingFavorite);

        _favoriteRepositoryMock
            .Setup(x => x.UpdateAsync(It.IsAny<FavoriteProperty>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Data.Should().BeFalse(); // toggled from true to false
        _favoriteRepositoryMock.Verify(x => x.UpdateAsync(existingFavorite, It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenExistingFavoriteIsFalse_ShouldToggleToTrue()
    {
        // Arrange
        var command = new AddFavoriteCommand { PropertyId = 1, UserId = 2 };
        var property = Property.Create("Test Property", 1);
        var existingFavorite = FavoriteProperty.Create(1, 2);
        existingFavorite.ToggleFavorite(); // set to false

        _propertyRepositoryMock
            .Setup(x => x.GetByIdAsync(It.IsAny<PropertyId>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(property);

        _favoriteRepositoryMock
            .Setup(x => x.GetByUserAndPropertyAsync(command.UserId, command.PropertyId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingFavorite);

        _favoriteRepositoryMock
            .Setup(x => x.UpdateAsync(It.IsAny<FavoriteProperty>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Data.Should().BeTrue(); // toggled back to true
    }
}
