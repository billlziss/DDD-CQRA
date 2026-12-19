using ApiKeyService.Domain.Entities;
using ApiKeyService.Domain.ValueObjects;
using ApiKeyService.Infrastructure.Context;
using ApiKeyService.Infrastructure.Repositories;
using Datum.Shared.Domain;
using Microsoft.EntityFrameworkCore;
using Moq;
using Xunit;
using FluentAssertions;

namespace ApiKeyService.Test.Infrastructure.Repositories;

public class ApiKeyRepositoryTests : IDisposable
{
    private readonly ApiKeyServiceDbContext _context;
    private readonly ApiKeyRepository _repository;
    private int _nextApiKeyId = 1;

    public ApiKeyRepositoryTests()
    {
        var options = new DbContextOptionsBuilder<ApiKeyServiceDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new ApiKeyServiceDbContext(
            options,
            Mock.Of<IDomainEventDispatcher>());
        
        _repository = new ApiKeyRepository(_context);
    }

    /// <summary>
    /// Helper method to save an entity and assign it a unique ID for InMemory database.
    /// InMemory database doesn't support IDENTITY columns, so we manually assign IDs using reflection.
    /// </summary>
    private async Task<ApiKey> SaveWithIdAsync(ApiKey apiKey)
    {
        // Set ID using reflection before adding to context
        var idProperty = typeof(ApiKey).BaseType!.GetProperty("Id");
        if (idProperty != null)
        {
            var newId = ApiKeyId.From(_nextApiKeyId++);
            idProperty.SetValue(apiKey, newId);
        }
        
        _context.ApiKeys.Add(apiKey);
        await _context.SaveChangesAsync();
        _context.ChangeTracker.Clear();
        
        return apiKey;
    }

    [Fact]
    public async Task GetByIdAsync_WithExistingId_ShouldReturnApiKey()
    {
        // Arrange
        var userId = UserId.From(1);
        var scopes = new List<Scope> { Scope.Create("read", "properties") };
        var apiKey = ApiKey.Create(userId, "Test Key", "hash", scopes, "user", null);
        
        await SaveWithIdAsync(apiKey);

        // Act
        var result = await _repository.GetByIdAsync(apiKey.Id, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(apiKey.Id);
        result.Label.Should().Be(apiKey.Label);
    }

    [Fact]
    public async Task GetByIdAsync_WithNonExistingId_ShouldReturnNull()
    {
        // Arrange
        var nonExistingId = ApiKeyId.From(999);

        // Act
        var result = await _repository.GetByIdAsync(nonExistingId, CancellationToken.None);

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetByKeyHashAsync_WithExistingHash_ShouldReturnApiKey()
    {
        // Arrange
        var userId = UserId.From(1);
        var scopes = new List<Scope> { Scope.Create("read", "properties") };
        var keyHash = "test-hash-123";
        var apiKey = ApiKey.Create(userId, "Test Key", keyHash, scopes, "user", null);
        
        await SaveWithIdAsync(apiKey);

        // Act
        var result = await _repository.GetByKeyHashAsync(keyHash, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.KeyHash.Should().Be(keyHash);
    }

    [Fact]
    public async Task GetByUserIdAsync_ShouldReturnAllKeysForUser()
    {
        // Arrange
        var userId1 = UserId.From(1);
        var userId2 = UserId.From(2);
        var scopes = new List<Scope> { Scope.Create("read", "properties") };

        var key1 = ApiKey.Create(userId1, "Key 1", "hash1", scopes, "user", null);
        var key2 = ApiKey.Create(userId1, "Key 2", "hash2", scopes, "user", null);
        var key3 = ApiKey.Create(userId2, "Key 3", "hash3", scopes, "user", null);

        // Save entities with unique IDs
        await SaveWithIdAsync(key1);
        await SaveWithIdAsync(key2);
        await SaveWithIdAsync(key3);

        // Act
        var result = await _repository.GetByUserIdAsync(userId1, CancellationToken.None);

        // Assert
        result.Should().HaveCount(2);
        result.All(k => k.UserId == userId1).Should().BeTrue();
    }

    [Fact]
    public async Task InsertAsync_ShouldAddApiKey()
    {
        // Arrange
        var userId = UserId.From(1);
        var scopes = new List<Scope> { Scope.Create("read", "properties") };
        var apiKey = ApiKey.Create(userId, "Test Key", "hash", scopes, "user", null);

        // Act
        var result = await _repository.InsertAsync(apiKey, CancellationToken.None);
        await _context.SaveChangesAsync();

        // Assert
        result.Should().NotBeNull();
        var saved = await _context.ApiKeys.FirstOrDefaultAsync(k => k.Id == apiKey.Id);
        saved.Should().NotBeNull();
        saved!.Label.Should().Be("Test Key");
    }

    [Fact]
    public async Task BulkUpdateLastUsedAsync_ShouldUpdateMultipleKeys()
    {
        // Arrange
        var userId = UserId.From(1);
        var scopes = new List<Scope> { Scope.Create("read", "properties") };
        
        var key1 = ApiKey.Create(userId, "Key 1", "hash1", scopes, "user", null);
        var key2 = ApiKey.Create(userId, "Key 2", "hash2", scopes, "user", null);
        
        // Save entities with unique IDs
        await SaveWithIdAsync(key1);
        await SaveWithIdAsync(key2);
        
        var updates = new Dictionary<int, DateTime>
        {
            { key1.Id.Value, DateTime.UtcNow.AddHours(-1) },
            { key2.Id.Value, DateTime.UtcNow.AddHours(-2) }
        };

        // Act
        await _repository.BulkUpdateLastUsedAsync(updates, CancellationToken.None);
        await _context.SaveChangesAsync();

        // Assert
        var updated1 = await _context.ApiKeys.FirstOrDefaultAsync(k => k.Id == key1.Id);
        var updated2 = await _context.ApiKeys.FirstOrDefaultAsync(k => k.Id == key2.Id);
        
        updated1!.LastUsedAt.Should().NotBeNull();
        updated2!.LastUsedAt.Should().NotBeNull();
    }

    public void Dispose()
    {
        _context.Dispose();
    }
}

