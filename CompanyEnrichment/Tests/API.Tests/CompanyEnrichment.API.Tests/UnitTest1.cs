using CompanyEnrichment.API.Commands;
using CompanyEnrichment.API.Interfaces;
using CompanyEnrichment.API.Models;
using CompanyEnrichment.Domain.DomainObjects;
using CompanyEnrichment.Domain.Interfaces;
using CompanyEnrichment.Domain.ValueObjects;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;

namespace CompanyEnrichment.API.Tests;

public class CreateCompanyCommandHandlerTests
{
    private readonly Mock<ICompanyRepository> _repositoryMock;
    private readonly Mock<IEnrichmentOrchestrator> _enrichmentOrchestratorMock;
    private readonly CreateCompanyCommandHandler _handler;

    public CreateCompanyCommandHandlerTests()
    {
        _repositoryMock = new Mock<ICompanyRepository>();
        _enrichmentOrchestratorMock = new Mock<IEnrichmentOrchestrator>();

        _handler = new CreateCompanyCommandHandler(
            _repositoryMock.Object,
            _enrichmentOrchestratorMock.Object,
            Mock.Of<ILogger<CreateCompanyCommandHandler>>());
    }

    [Fact]
    public async Task Handle_WithNewCompanyAndNoDomain_ShouldCreateAndReturnSuccess()
    {
        // Arrange
        var command = new CreateCompanyCommand("Acme Corp", null, EnrichImmediately: false);

        _repositoryMock
            .Setup(x => x.AddAsync(It.IsAny<Company>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _repositoryMock
            .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.Name.Should().Be("Acme Corp");
        _repositoryMock.Verify(x => x.AddAsync(It.IsAny<Company>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithDuplicateDomain_ShouldReturnConflict()
    {
        // Arrange
        var command = new CreateCompanyCommand("Acme Corp", "acme.com", EnrichImmediately: false);

        _repositoryMock
            .Setup(x => x.ExistsAsync(It.IsAny<CompanyDomain>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeFalse();
        result.ErrorType.Should().Be(Common.ResultErrorType.Conflict);
        _repositoryMock.Verify(x => x.AddAsync(It.IsAny<Company>(), It.IsAny<CancellationToken>()), Times.Never);
    }

    [Fact]
    public async Task Handle_WithNewDomain_ShouldCheckForDuplicateBeforeCreating()
    {
        // Arrange
        var command = new CreateCompanyCommand("Acme Corp", "acme.com", EnrichImmediately: false);

        _repositoryMock
            .Setup(x => x.ExistsAsync(It.IsAny<CompanyDomain>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        _repositoryMock
            .Setup(x => x.AddAsync(It.IsAny<Company>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _repositoryMock
            .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        _repositoryMock.Verify(x => x.ExistsAsync(It.IsAny<CompanyDomain>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithEnrichImmediatelyTrue_ShouldCallEnrichmentOrchestrator()
    {
        // Arrange
        var command = new CreateCompanyCommand("Acme Corp", null, EnrichImmediately: true);

        _repositoryMock
            .Setup(x => x.AddAsync(It.IsAny<Company>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _repositoryMock
            .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _enrichmentOrchestratorMock
            .Setup(x => x.EnrichAsync(It.IsAny<Company>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        _enrichmentOrchestratorMock.Verify(x => x.EnrichAsync(It.IsAny<Company>(), It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_WithEnrichImmediatelyFalse_ShouldNotCallEnrichmentOrchestrator()
    {
        // Arrange
        var command = new CreateCompanyCommand("Acme Corp", null, EnrichImmediately: false);

        _repositoryMock
            .Setup(x => x.AddAsync(It.IsAny<Company>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);
        _repositoryMock
            .Setup(x => x.SaveChangesAsync(It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        _enrichmentOrchestratorMock.Verify(x => x.EnrichAsync(It.IsAny<Company>(), It.IsAny<CancellationToken>()), Times.Never);
    }
}
