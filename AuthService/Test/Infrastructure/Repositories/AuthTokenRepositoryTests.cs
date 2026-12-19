using AuthService.Domain.Entities;
using AuthService.Domain.ValueObjects;
using AuthService.Infrastructure.Context;
using AuthService.Infrastructure.Repositories;
using Datum.Shared.Domain;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;
using FluentAssertions;

namespace AuthService.Test.Infrastructure.Repositories;

public class AuthTokenRepositoryTests : IDisposable
{
    private readonly AuthDbContext _context;
    private readonly AuthTokenRepository _repository;

    public AuthTokenRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<AuthDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new AuthDbContext(options);
        
        _repository = new AuthTokenRepository(_context);
    }

    [Fact]
    public async Task GetByIdAsync_WithExistingId_ShouldReturnToken()
    {
        // Arrange
        var userId = UserId.From(1);
        var token = AuthToken.Create(userId, "refresh-token", null, ApiContext.Parent, null, 30);
        
        // Set shadow property _userId before adding to context (EF Core uses shadow property for FK)
        var entry = _context.Entry(token);
        entry.Property("_userId").CurrentValue = userId.Value;
        
        _context.AuthTokens.Add(token);
        await _context.SaveChangesAsync();
        _context.ChangeTracker.Clear();

        // Act
        var result = await _repository.GetByIdAsync(token.Id, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(token.Id);
        result.RefreshToken.Should().Be(token.RefreshToken);
        result.UserId.Should().Be(userId);
    }

    [Fact]
    public async Task GetByRefreshTokenAsync_WithExistingToken_ShouldReturnToken()
    {
        // Arrange
        var userId = UserId.From(1);
        var refreshToken = "test-refresh-token";
        var token = AuthToken.Create(userId, refreshToken, null, ApiContext.Parent, null, 30);
        
        // Set shadow property _userId before adding to context (EF Core uses shadow property for FK)
        var entry = _context.Entry(token);
        entry.Property("_userId").CurrentValue = userId.Value;
        
        _context.AuthTokens.Add(token);
        await _context.SaveChangesAsync();
        _context.ChangeTracker.Clear();

        // Act
        var result = await _repository.GetByRefreshTokenAsync(refreshToken, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.RefreshToken.Should().Be(refreshToken);
        result.UserId.Should().Be(userId);
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}


