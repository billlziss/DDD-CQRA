using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using PropertyService.Application.Commands.Property;
using PropertyService.Domain.Entities;
using PropertyService.Domain.Interfaces;
using PropertyService.Domain.ValueObjects;
using Xunit;

namespace PropertyService.Test.Application.Commands;

public class RecordPageViewCommandHandlerTests
{
    private readonly Mock<IPropertyRepository> _propertyRepositoryMock;
    private readonly Mock<IPropertyPageViewRepository> _pageViewRepositoryMock;
    private readonly RecordPageViewCommandHandler _handler;

    public RecordPageViewCommandHandlerTests()
    {
        _propertyRepositoryMock = new Mock<IPropertyRepository>();
        _pageViewRepositoryMock = new Mock<IPropertyPageViewRepository>();

        _handler = new RecordPageViewCommandHandler(
            _propertyRepositoryMock.Object,
            _pageViewRepositoryMock.Object,
            Mock.Of<ILogger<RecordPageViewCommandHandler>>());
    }

    [Fact]
    public async Task Handle_WhenPropertyNotFound_ShouldReturnNotFound()
    {
        // Arrange
        var command = new RecordPageViewCommand { PropertyId = 99 };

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
    public async Task Handle_WithValidProperty_ShouldRecordPageViewAndReturnTrue()
    {
        // Arrange
        var command = new RecordPageViewCommand
        {
            PropertyId = 1,
            UserId = 5,
            UserIpAddress = "10.0.0.1",
            DeviceType = 0,
            ConfigurationId = 10
        };
        var property = Property.Create("Test Property", 1);

        _propertyRepositoryMock
            .Setup(x => x.GetByIdAsync(It.IsAny<PropertyId>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(property);

        _pageViewRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<PropertyPageView>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Data.Should().BeTrue();
        _pageViewRepositoryMock.Verify(
            x => x.AddAsync(It.Is<PropertyPageView>(pv =>
                pv.PropertyId == command.PropertyId &&
                pv.UserId == command.UserId &&
                pv.UserIpAddress == command.UserIpAddress &&
                pv.DeviceType == command.DeviceType &&
                pv.ConfigurationId == command.ConfigurationId),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WithAnonymousUser_ShouldRecordPageViewWithNullUserId()
    {
        // Arrange
        var command = new RecordPageViewCommand
        {
            PropertyId = 1,
            UserId = null,
            UserIpAddress = "10.0.0.1",
            DeviceType = 1
        };
        var property = Property.Create("Test Property", 1);

        _propertyRepositoryMock
            .Setup(x => x.GetByIdAsync(It.IsAny<PropertyId>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(property);

        _pageViewRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<PropertyPageView>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        _pageViewRepositoryMock.Verify(
            x => x.AddAsync(It.Is<PropertyPageView>(pv => pv.UserId == null), It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
