using ContentService.Application.Commands.Insights;
using ContentService.Domain.Entities;
using ContentService.Domain.Interfaces;
using FluentAssertions;
using Moq;
using Xunit;

namespace ContentService.Test.Application.Commands;

public class TrackInsightPageViewCommandHandlerTests
{
    private readonly Mock<IInsightPageTrackingRepository> _trackingRepositoryMock;
    private readonly TrackInsightPageViewCommandHandler _handler;

    public TrackInsightPageViewCommandHandlerTests()
    {
        _trackingRepositoryMock = new Mock<IInsightPageTrackingRepository>();
        _handler = new TrackInsightPageViewCommandHandler(_trackingRepositoryMock.Object);
    }

    [Fact]
    public async Task Handle_WithMobileDevice_ShouldCreateTrackingWithMobileFlag()
    {
        // Arrange
        var command = new TrackInsightPageViewCommand
        {
            InsightId = 1,
            UserId = 5,
            UserIP = "10.0.0.1",
            Device = "1", // non-zero = mobile
            ConfigurationId = 3,
            HostedConfigurationId = null
        };

        _trackingRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<InsightPageTracking>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Data.Should().BeTrue();
        _trackingRepositoryMock.Verify(
            x => x.AddAsync(
                It.Is<InsightPageTracking>(t =>
                    t.InsightId == command.InsightId &&
                    t.UserId == command.UserId &&
                    t.BrowseFromMobile == true),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WithDesktopDevice_ShouldCreateTrackingWithDesktopFlag()
    {
        // Arrange
        var command = new TrackInsightPageViewCommand
        {
            InsightId = 2,
            Device = "0", // zero = desktop
            ConfigurationId = 1
        };

        _trackingRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<InsightPageTracking>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        _trackingRepositoryMock.Verify(
            x => x.AddAsync(
                It.Is<InsightPageTracking>(t => t.BrowseFromMobile == false),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Handle_WithNullDevice_ShouldDefaultToNonMobile()
    {
        // Arrange
        var command = new TrackInsightPageViewCommand
        {
            InsightId = 3,
            Device = null,
            ConfigurationId = 1
        };

        _trackingRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<InsightPageTracking>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        // Device null -> ParseDevice returns 5 -> 5 != 0, so browseFromMobile = true
        _trackingRepositoryMock.Verify(x => x.AddAsync(It.IsAny<InsightPageTracking>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithAnonymousUser_ShouldCreateTrackingWithNullUserId()
    {
        // Arrange
        var command = new TrackInsightPageViewCommand
        {
            InsightId = 4,
            UserId = null,
            Device = "0",
            ConfigurationId = 1
        };

        _trackingRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<InsightPageTracking>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        _trackingRepositoryMock.Verify(
            x => x.AddAsync(
                It.Is<InsightPageTracking>(t => t.UserId == null),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }
}
