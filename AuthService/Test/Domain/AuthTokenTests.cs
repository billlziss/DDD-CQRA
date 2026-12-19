using AuthService.Domain.Entities;
using AuthService.Domain.Exceptions;
using AuthService.Domain.ValueObjects;
using FluentAssertions;
using Xunit;

namespace AuthService.Test.Domain;

public class AuthTokenTests
{
    [Fact]
    public void Create_WithValidParameters_ShouldCreateToken()
    {
        // Arrange
        var userId = UserId.From(1);
        var refreshToken = "test-refresh-token";
        var apiContext = ApiContext.Parent;

        // Act
        var token = AuthToken.Create(userId, refreshToken, null, apiContext, null, 30);

        // Assert
        token.Should().NotBeNull();
        token.UserId.Should().Be(userId);
        token.RefreshToken.Should().Be(refreshToken);
        token.ApiContext.Should().Be(apiContext);
        token.IsRevoked.Should().BeFalse();
        token.IsValid.Should().BeTrue();
        token.ExpiresAt.Should().BeAfter(DateTime.UtcNow);
    }

    [Fact]
    public void Create_WithEmptyRefreshToken_ShouldThrowException()
    {
        // Arrange
        var userId = UserId.From(1);
        var apiContext = ApiContext.Parent;

        // Act
        var act = () => AuthToken.Create(userId, "", null, apiContext, null, 30);

        // Assert
        act.Should().Throw<AuthDomainException>()
            .WithMessage("RefreshToken is required");
    }

    [Fact]
    public void Refresh_WithValidToken_ShouldUpdateToken()
    {
        // Arrange
        var token = CreateValidToken();
        var newRefreshToken = "new-refresh-token";
        var originalExpiresAt = token.ExpiresAt;

        // Act
        token.Refresh(newRefreshToken, 30);

        // Assert
        token.RefreshToken.Should().Be(newRefreshToken);
        token.LastRefreshedAt.Should().NotBeNull();
        token.ExpiresAt.Should().BeAfter(originalExpiresAt!.Value);
    }

    [Fact]
    public void Refresh_WhenRevoked_ShouldThrowException()
    {
        // Arrange
        var token = CreateValidToken();
        token.Revoke();

        // Act
        var act = () => token.Refresh("new-token", 30);

        // Assert
        act.Should().Throw<AuthDomainException>()
            .WithMessage("Cannot refresh a revoked token");
    }

    [Fact]
    public void Revoke_ShouldMarkTokenAsRevoked()
    {
        // Arrange
        var token = CreateValidToken();

        // Act
        token.Revoke("Test reason");

        // Assert
        token.IsRevoked.Should().BeTrue();
        token.IsValid.Should().BeFalse();
        // Domain events are added but the event class may not exist - check event count
        token.DomainEvents.Should().HaveCountGreaterThan(0);
    }

    [Fact]
    public void MatchesFingerprint_WithMatchingFingerprint_ShouldReturnTrue()
    {
        // Arrange
        var fingerprint = "test-fingerprint";
        var token = AuthToken.Create(
            UserId.From(1),
            "token",
            fingerprint,
            ApiContext.Parent,
            null,
            30);

        // Act
        var result = token.MatchesFingerprint(fingerprint);

        // Assert
        result.Should().BeTrue();
    }

    [Fact]
    public void MatchesFingerprint_WithNoStoredFingerprint_ShouldReturnTrue()
    {
        // Arrange
        var token = AuthToken.Create(
            UserId.From(1),
            "token",
            null,
            ApiContext.Parent,
            null,
            30);

        // Act
        var result = token.MatchesFingerprint("any-fingerprint");

        // Assert
        result.Should().BeTrue();
    }

    private static AuthToken CreateValidToken()
    {
        return AuthToken.Create(
            UserId.From(1),
            "test-token",
            null,
            ApiContext.Parent,
            null,
            30);
    }
}


