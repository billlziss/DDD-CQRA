using AuthService.Application.Commands;
using AuthService.Application.Commands.Handlers;
using AuthService.Application.Models;
using AuthService.Application.Services;
using AuthService.Domain.Entities;
using AuthService.Domain.Interfaces;
using AuthService.Domain.ValueObjects;
using FluentAssertions;
using Moq;
using Xunit;

namespace AuthService.Test.Application.Commands;

public class LoginCommandHandlerTests
{
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<IPasswordService> _passwordServiceMock;
    private readonly Mock<ITokenService> _tokenServiceMock;
    private readonly Mock<ITenantResolutionService> _tenantResolutionServiceMock;
    private readonly LoginCommandHandler _handler;

    public LoginCommandHandlerTests()
    {
        _userRepositoryMock = new Mock<IUserRepository>();
        _passwordServiceMock = new Mock<IPasswordService>();
        _tokenServiceMock = new Mock<ITokenService>();
        _tenantResolutionServiceMock = new Mock<ITenantResolutionService>();

        _handler = new LoginCommandHandler(
            _userRepositoryMock.Object,
            _tokenServiceMock.Object,
            _passwordServiceMock.Object,
            _tenantResolutionServiceMock.Object,
            Mock.Of<Microsoft.Extensions.Logging.ILogger<LoginCommandHandler>>());
    }

    [Fact]
    public async Task Handle_WithValidCredentials_ShouldReturnAuthResult()
    {
        // Arrange
        var email = "test@example.com";
        var password = "password123";
        var user = User.Create(email);
        user.PasswordHash = "hashed-password";
        // Set a valid User ID (User inherits from IdentityUser<int> which has Id property)
        typeof(User).BaseType!.GetProperty("Id")!.SetValue(user, 1);

        var request = new LoginCommand
        {
            Email = email,
            Password = password,
            Fingerprint = null,
            ApiContext = "parent",
            ConfigurationId = null,
            IsSocialLogin = false
        };

        var tokenResult = new TokenCreatedResult
        {
            AccessToken = "access-token",
            RefreshToken = "refresh-token",
            ExpiresAt = DateTime.UtcNow.AddMinutes(15)
        };

        _userRepositoryMock
            .Setup(x => x.GetByEmailAsync(email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        var passwordResult = new PasswordVerificationResult { IsValid = true };
        _passwordServiceMock
            .Setup(x => x.VerifyPasswordAsync(user, password, It.IsAny<CancellationToken>()))
            .ReturnsAsync(passwordResult);

        _userRepositoryMock
            .Setup(x => x.GetRolesAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new List<string> { "User" });

        _userRepositoryMock
            .Setup(x => x.UpdateAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _tokenServiceMock
            .Setup(x => x.GenerateTokensAsync(
                It.IsAny<User>(),
                It.IsAny<IList<string>>(),
                It.IsAny<string>(),
                It.IsAny<ApiContext>()))
            .ReturnsAsync(tokenResult);

        // Act
        var result = await _handler.Handle(request, CancellationToken.None);

        // Assert
        result.Success.Should().BeTrue();
        result.Data.Should().NotBeNull();
        result.Data!.Tokens.AccessToken.Should().Be(tokenResult.AccessToken);
        result.Data.Tokens.RefreshToken.Should().Be(tokenResult.RefreshToken);
    }

    [Fact]
    public async Task Handle_WithInvalidPassword_ShouldReturnFailure()
    {
        // Arrange
        var email = "test@example.com";
        var password = "wrong-password";
        var user = User.Create(email);
        user.PasswordHash = "hashed-password";
        // Set a valid User ID (User inherits from IdentityUser<int> which has Id property)
        typeof(User).BaseType!.GetProperty("Id")!.SetValue(user, 1);

        var request = new LoginCommand
        {
            Email = email,
            Password = password,
            Fingerprint = null,
            ApiContext = "parent",
            ConfigurationId = null,
            IsSocialLogin = false
        };

        _userRepositoryMock
            .Setup(x => x.GetByEmailAsync(email, It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _passwordServiceMock
            .Setup(x => x.VerifyPasswordAsync(user, password, It.IsAny<CancellationToken>()))
            .ReturnsAsync(PasswordVerificationResult.Failed());

        // Act
        var result = await _handler.Handle(request, CancellationToken.None);

        // Assert
        result.Success.Should().BeFalse();
        result.Error.Should().Contain("Invalid");
    }
}


