using DocumentService.Application.Commands.Agreement;
using DocumentService.Domain.Entities;
using DocumentService.Domain.Interfaces;
using DocumentService.Domain.Services;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Moq;
using Xunit;

namespace DocumentService.Test.Application.Commands;

public class SignAgreementCommandHandlerTests
{
    private readonly Mock<IAgreementRepository> _agreementRepositoryMock;
    private readonly Mock<IUserPropertyRelationshipRepository> _relationshipRepositoryMock;
    private readonly Mock<IBlobStorageService> _blobStorageServiceMock;
    private readonly Mock<IConfiguration> _configurationMock;
    private readonly SignAgreementCommandHandler _handler;

    public SignAgreementCommandHandlerTests()
    {
        _agreementRepositoryMock = new Mock<IAgreementRepository>();
        _relationshipRepositoryMock = new Mock<IUserPropertyRelationshipRepository>();
        _blobStorageServiceMock = new Mock<IBlobStorageService>();
        _configurationMock = new Mock<IConfiguration>();

        _configurationMock
            .Setup(x => x["AzureStorage:AgreementContainer"])
            .Returns("agreements");

        _handler = new SignAgreementCommandHandler(
            _agreementRepositoryMock.Object,
            _relationshipRepositoryMock.Object,
            _blobStorageServiceMock.Object,
            _configurationMock.Object,
            Mock.Of<ILogger<SignAgreementCommandHandler>>());
    }

    [Fact]
    public async Task Handle_WhenAlreadySigned_ShouldReturnExistingDocId()
    {
        // Arrange
        var command = new SignAgreementCommand
        {
            UserId = 1,
            PropertyId = 10,
            UserName = "John Doe",
            UserEmail = "john@example.com"
        };
        var existingAgreement = Agreement.Create(command.UserId, command.PropertyId, email: command.UserEmail);

        _agreementRepositoryMock
            .Setup(x => x.GetByUserAndPropertyAsync(command.UserId, command.PropertyId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(existingAgreement);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Data!.DocId.Should().Be(existingAgreement.DocId);
        result.Data.Success.Should().BeTrue();
        _agreementRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Agreement>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WhenNotSigned_ShouldCreateAgreementAndReturnDocId()
    {
        // Arrange
        var command = new SignAgreementCommand
        {
            UserId = 1,
            PropertyId = 10,
            UserName = "John Doe",
            UserEmail = "john@example.com",
            IpAddress = "10.0.0.1",
            ConfigurationId = 5
        };
        var relationship = UserPropertyRelationship.Create(command.UserId, command.PropertyId);

        _agreementRepositoryMock
            .Setup(x => x.GetByUserAndPropertyAsync(command.UserId, command.PropertyId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Agreement?)null);

        _agreementRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<Agreement>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _relationshipRepositoryMock
            .Setup(x => x.GetOrCreateAsync(command.UserId, command.PropertyId, command.ConfigurationId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(relationship);

        _relationshipRepositoryMock
            .Setup(x => x.UpdateAsync(It.IsAny<UserPropertyRelationship>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _blobStorageServiceMock
            .Setup(x => x.GetSasUrlAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<TimeSpan>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync("https://blob.example.com/agreements/file.pdf?sas=token");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Data!.DocId.Should().NotBeNullOrEmpty();
        result.Data.Success.Should().BeTrue();
        result.Data.PdfUrl.Should().NotBeNullOrEmpty();

        _agreementRepositoryMock.Verify(x => x.AddAsync(It.IsAny<Agreement>(), It.IsAny<CancellationToken>()), Times.Once);
        _relationshipRepositoryMock.Verify(x => x.UpdateAsync(It.IsAny<UserPropertyRelationship>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WhenBlobUrlIsEmpty_ShouldReturnNullPdfUrl()
    {
        // Arrange
        var command = new SignAgreementCommand
        {
            UserId = 2,
            PropertyId = 20,
            UserName = "Jane Doe",
            UserEmail = "jane@example.com"
        };
        var relationship = UserPropertyRelationship.Create(command.UserId, command.PropertyId);

        _agreementRepositoryMock
            .Setup(x => x.GetByUserAndPropertyAsync(command.UserId, command.PropertyId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Agreement?)null);

        _agreementRepositoryMock
            .Setup(x => x.AddAsync(It.IsAny<Agreement>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _relationshipRepositoryMock
            .Setup(x => x.GetOrCreateAsync(command.UserId, command.PropertyId, It.IsAny<int?>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(relationship);

        _relationshipRepositoryMock
            .Setup(x => x.UpdateAsync(It.IsAny<UserPropertyRelationship>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _blobStorageServiceMock
            .Setup(x => x.GetSasUrlAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<TimeSpan>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(string.Empty);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Data!.PdfUrl.Should().BeNull();
    }
}
