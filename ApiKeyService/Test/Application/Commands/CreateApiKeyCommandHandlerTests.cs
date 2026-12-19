using ApiKeyService.Application.Commands;
using ApiKeyService.Application.Commands.Handlers;
using ApiKeyService.Application.Models.ApiKey;
using ApiKeyService.Application.Services;
using ApiKeyService.Domain.Interfaces;
using ApiKeyService.Domain.ValueObjects;
using FluentAssertions;
using Moq;
using Xunit;

namespace ApiKeyService.Test.Application.Commands;

public class CreateApiKeyCommandHandlerTests
{
    private readonly Mock<IApiKeyRepository> _repositoryMock;
    private readonly Mock<IScopeValidationService> _scopeValidationServiceMock;
    private readonly Mock<IApiKeyHashingService> _hashingServiceMock;
    private readonly Mock<ISaveChanges> _saveChangesMock;
    private readonly CreateApiKeyCommandHandler _handler;

    public CreateApiKeyCommandHandlerTests()
    {
        _repositoryMock = new Mock<IApiKeyRepository>();
        _scopeValidationServiceMock = new Mock<IScopeValidationService>();
        _hashingServiceMock = new Mock<IApiKeyHashingService>();
        _saveChangesMock = new Mock<ISaveChanges>();

        _handler = new CreateApiKeyCommandHandler(
            _repositoryMock.Object,
            _hashingServiceMock.Object,
            _scopeValidationServiceMock.Object,
            _saveChangesMock.Object,
            Mock.Of<Microsoft.Extensions.Logging.ILogger<CreateApiKeyCommandHandler>>());
    }

    [Fact]
    public async Task Handle_WithValidRequest_ShouldCreateApiKey()
    {
        // Arrange
        var request = new CreateApiKeyCommand(
            UserId: 1,
            CreatedBy: "testuser",
            Request: new ApiKeyCreateRequestModel(
                "Test Key",
                new List<string> { "read:properties" },
                DateTime.UtcNow.AddDays(30)));

        var plaintextKey = "test-key";
        var keyHash = "test-hash";

        _scopeValidationServiceMock
            .Setup(x => x.ValidateScopesAsync(It.IsAny<List<string>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<string>());

        _hashingServiceMock
            .Setup(x => x.GenerateSecureKey())
            .Returns(plaintextKey);

        _hashingServiceMock
            .Setup(x => x.GetOrComputeHashAsync(plaintextKey, It.IsAny<CancellationToken>()))
            .ReturnsAsync(keyHash);

        _repositoryMock
            .Setup(x => x.InsertAsync(It.IsAny<ApiKeyService.Domain.Entities.ApiKey>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((ApiKeyService.Domain.Entities.ApiKey key, CancellationToken ct) => key);

        _saveChangesMock
            .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(1);

        // Act
        var result = await _handler.Handle(request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.PlaintextKey.Should().Be(plaintextKey);

        _repositoryMock.Verify(x => x.InsertAsync(It.IsAny<ApiKeyService.Domain.Entities.ApiKey>(), It.IsAny<CancellationToken>()), Times.Once);
        _saveChangesMock.Verify(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithInvalidScopes_ShouldReturnFailure()
    {
        // Arrange
        var request = new CreateApiKeyCommand(
            UserId: 1,
            CreatedBy: "testuser",
            Request: new ApiKeyCreateRequestModel(
                "Test Key",
                new List<string> { "invalid:scope" },
                null));

        _scopeValidationServiceMock
            .Setup(x => x.ValidateScopesAsync(It.IsAny<List<string>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<string> { "invalid:scope" });

        // Act
        var result = await _handler.Handle(request, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.Error.Should().Contain("Invalid scopes");
        _repositoryMock.Verify(x => x.InsertAsync(It.IsAny<ApiKeyService.Domain.Entities.ApiKey>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}

