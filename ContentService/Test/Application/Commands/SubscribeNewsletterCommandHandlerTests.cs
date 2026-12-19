using ContentService.Application.Commands.Newsletter;
using ContentService.Domain.Entities;
using ContentService.Domain.Interfaces;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace ContentService.Test.Application.Commands;

public class SubscribeNewsletterCommandHandlerTests
{
    private readonly Mock<INewsletterRepository> _newsletterRepositoryMock;
    private readonly SubscribeNewsletterCommandHandler _handler;

    public SubscribeNewsletterCommandHandlerTests()
    {
        _newsletterRepositoryMock = new Mock<INewsletterRepository>();
        _handler = new SubscribeNewsletterCommandHandler(
            _newsletterRepositoryMock.Object,
            Mock.Of<ILogger<SubscribeNewsletterCommandHandler>>());
    }

    [Fact]
    public async Task Handle_WithNewEmail_ShouldCreateSubscriptionAndReturnSuccess()
    {
        // Arrange
        var command = new SubscribeNewsletterCommand
        {
            Email = "new@example.com",
            UserId = 1,
            RequestIp = "10.0.0.1"
        };

        var createdNewsletter = Newsletter.Create(command.Email, command.UserId, command.RequestIp);

        _newsletterRepositoryMock
            .Setup(x => x.GetByEmailAsync(command.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Newsletter?)null);

        _newsletterRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<Newsletter>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(createdNewsletter);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Message.Should().Be("Thank you for subscribing!");
        _newsletterRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Newsletter>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithDuplicateEmail_ShouldReturnSuccessWithoutCreating()
    {
        // Arrange
        var command = new SubscribeNewsletterCommand { Email = "existing@example.com" };
        var existingNewsletter = Newsletter.Create(command.Email);

        _newsletterRepositoryMock
            .Setup(x => x.GetByEmailAsync(command.Email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingNewsletter);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Data!.Message.Should().Be("Thank you for subscribing!");
        _newsletterRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Newsletter>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WhenRepositoryThrows_ShouldReturnFailure()
    {
        // Arrange
        var command = new SubscribeNewsletterCommand { Email = "user@example.com" };

        _newsletterRepositoryMock
            .Setup(x => x.GetByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Database error"));

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeFalse();
        result.Error.Should().NotBeNullOrEmpty();
    }
}
