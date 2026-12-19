using AuthService.Application.Configuration;
using AuthService.Application.Services;
using AuthService.Domain.Entities;
using AuthService.Domain.Interfaces;
using AuthService.Domain.ValueObjects;
using FluentAssertions;
using Microsoft.Extensions.Options;
using Moq;
using Xunit;

namespace AuthService.Test.Application.Services;

public class TokenServiceTests
{
    private readonly Mock<IAuthTokenRepository> _tokenRepositoryMock;
    private readonly Mock<IUserRepository> _userRepositoryMock;
    private readonly Mock<ITokenBlacklistService> _blacklistServiceMock;
    private readonly TokenService _tokenService;
    private readonly JwtConfig _config;

    public TokenServiceTests()
    {
        _tokenRepositoryMock = new Mock<IAuthTokenRepository>();
        _userRepositoryMock = new Mock<IUserRepository>();
        _blacklistServiceMock = new Mock<ITokenBlacklistService>();

        _config = new JwtConfig
        {
            Key = new string('a', 64), // 64 character key for HS256
            Issuer = "test-issuer",
            Audience = "test-audience",
            AccessLifetime = 15,
            RefreshLifetimeDays = 30
        };

        _tokenService = new TokenService(
            Options.Create(_config),
            _tokenRepositoryMock.Object,
            _userRepositoryMock.Object,
            _blacklistServiceMock.Object,
            Mock.Of<Microsoft.Extensions.Logging.ILogger<TokenService>>());
    }

    [Fact]
    public async Task GenerateTokensAsync_WithValidUser_ShouldGenerateTokens()
    {
        // Arrange
        var user = User.Create("test@example.com");
        // Set a valid User ID (User inherits from IdentityUser<int> which has Id property)
        typeof(User).BaseType!.GetProperty("Id")!.SetValue(user, 1);
        var roles = new List<string> { "User" };
        var apiContext = ApiContext.Parent;

        _userRepositoryMock
            .Setup(x => x.GetByIdAsync(It.IsAny<UserId>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(user);

        _tokenRepositoryMock
            .Setup(x => x.InsertAsync(It.IsAny<AuthToken>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((AuthToken token, CancellationToken ct) => token);

        // Act
        var result = await _tokenService.GenerateTokensAsync(user, roles, null, apiContext);

        // Assert
        result.Should().NotBeNull();
        result.AccessToken.Should().NotBeNullOrEmpty();
        result.RefreshToken.Should().NotBeNullOrEmpty();
        result.ExpiresAt.Should().BeAfter(DateTime.UtcNow);
        result.ExpiresAt.Should().BeBefore(DateTime.UtcNow.AddMinutes(_config.AccessLifetime + 1));
    }

    [Fact]
    public async Task ValidateTokenAsync_WithValidToken_ShouldReturnUserId()
    {
        // Arrange
        var user = User.Create("test@example.com");
        // Set a valid User ID (User inherits from IdentityUser<int> which has Id property)
        typeof(User).BaseType!.GetProperty("Id")!.SetValue(user, 1);
        var roles = new List<string> { "User" };
        var apiContext = ApiContext.Parent;

        var tokenResult = await _tokenService.GenerateTokensAsync(user, roles, null, apiContext);

        // Act
        var result = _tokenService.ValidateToken(tokenResult.AccessToken);

        // Assert
        result.Should().NotBeNull();
        result.IsValid.Should().BeTrue();
        result.User.Should().NotBeNull();
        result.User!.Id.Should().BeGreaterThan(0);
    }

    [Fact]
    public void ValidateToken_WithInvalidToken_ShouldReturnInvalid()
    {
        // Act
        var result = _tokenService.ValidateToken("invalid-token");

        // Assert
        result.Should().NotBeNull();
        result.IsValid.Should().BeFalse();
    }
}


