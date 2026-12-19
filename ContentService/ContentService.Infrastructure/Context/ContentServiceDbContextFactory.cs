using Microsoft.EntityFrameworkCore;

namespace ContentService.Infrastructure.Context;

/// <summary>
/// Factory for creating ContentServiceDbContext instances.
/// This factory creates its own DbContextOptions internally, avoiding lifetime conflicts
/// with the scoped DbContext registration.
/// </summary>
public class ContentServiceDbContextFactory : IDbContextFactory<ContentServiceDbContext>
{
    private readonly DbContextOptions<ContentServiceDbContext> _options;

    public ContentServiceDbContextFactory(DbContextOptions<ContentServiceDbContext> options)
    {
        _options = options;
    }

    public ContentServiceDbContext CreateDbContext()
    {
        return new ContentServiceDbContext(_options);
    }
}

