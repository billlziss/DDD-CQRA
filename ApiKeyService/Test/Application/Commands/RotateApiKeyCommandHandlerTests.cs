using ApiKeyService.Application.Commands;
using ApiKeyService.Application.Commands.Handlers;
using ApiKeyService.Application.Models.ApiKey;
using ApiKeyService.Application.Services;
using ApiKeyService.Domain.Entities;
using ApiKeyService.Domain.Interfaces;
using ApiKeyService.Domain.ValueObjects;
using Datum.Shared.Api;
using FluentAssertions;
using Moq;
using Xunit;

namespace ApiKeyService.Test.Application.Commands;

public class RotateApiKeyCommandHandlerTests
{
    private readonly Mock<IApiKeyAuthorizationService> _authorizationServiceMock;
    private readonly Mock<IApiKeyRepository> _repositoryMock;
    private readonly Mock<IApiKeyHashingService> _hashingServiceMock;
    private readonly Mock<ISaveChanges> _saveChangesMock;
    private readonly RotateApiKeyCommandHandler _handler;

    public RotateApiKeyCommandHandlerTests()
    {
        _authorizationServiceMock = new Mock<IApiKeyAuthorizationService>();
        _repositoryMock = new Mock<IApiKeyRepository>();
        _hashingServiceMock = new Mock<IApiKeyHashingService>();
        _saveChangesMock = new Mock<ISaveChanges>();

        _handler = new RotateApiKeyCommandHandler(
            _authorizationServiceMock.Object,
            _repositoryMock.Object,
            _hashingServiceMock.Object,
            _saveChangesMock.Object,
            Mock.Of<Microsoft.Extensions.Logging.ILogger<RotateApiKeyCommandHandler>>());
    }

    [Fact]
    public async Task Handle_WithValidRequest_ShouldRotateApiKey()
    {
        // Arrange
        var userId = UserId.From(1);
        var existingScopes = new List<Scope> { Scope.Create("read", "properties") };
        var existingApiKey = ApiKey.Create(userId, "Test Key", "old-hash", existingScopes, "user", DateTime.UtcNow.AddDays(30));

        var request = new RotateApiKeyCommand(
            ApiKeyId: existingApiKey.Id.Value,
            UserId: 1,
            RotatedBy: "admin",
            ImmediateRevoke: false);

        var plaintextKey = "new-key";
        var keyHash = "new-hash";

        _authorizationServiceMock
            .Setup(x => x.AuthorizeAccessAsync(request.ApiKeyId, request.UserId, "rotate", It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<ApiKeyService.Domain.Entities.ApiKey>.Success(existingApiKey));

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
    public async Task Handle_WithImmediateRevoke_ShouldRevokeOldKey()
    {
        // Arrange
        var userId = UserId.From(1);
        var existingScopes = new List<Scope> { Scope.Create("read", "properties") };
        var existingApiKey = ApiKey.Create(userId, "Test Key", "old-hash", existingScopes, "user", DateTime.UtcNow.AddDays(30));

        var request = new RotateApiKeyCommand(
            ApiKeyId: existingApiKey.Id.Value,
            UserId: 1,
            RotatedBy: "admin",
            ImmediateRevoke: true);

        _authorizationServiceMock
            .Setup(x => x.AuthorizeAccessAsync(request.ApiKeyId, request.UserId, "rotate", It.IsAny<CancellationToken>()))
            .ReturnsAsync(Result<ApiKeyService.Domain.Entities.ApiKey>.Success(existingApiKey));

        _hashingServiceMock
            .Setup(x => x.GenerateSecureKey())
            .Returns("new-key");

        _hashingServiceMock
            .Setup(x => x.GetOrComputeHashAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync("new-hash");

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
        existingApiKey.IsRevoked.Should().BeTrue();
        _repositoryMock.Verify(x => x.UpdateAsync(existingApiKey, It.IsAny<CancellationToken>()), Times.Once);
    }
}

