using PropertyService.Infrastructure.Context;
using Microsoft.Extensions.Logging;

namespace PropertyService.Infrastructure.Seeding;

/// <summary>
/// Interface for database seeding operations.
/// </summary>
public interface IDatabaseSeeder
{
    Task SeedAsync(CancellationToken ct = default);
}

/// <summary>
/// Service for seeding initial data for PropertyService.
/// Since PropertyService uses existing Property table, seeding is minimal.
/// </summary>
public class DatabaseSeeder : IDatabaseSeeder
{
    private readonly PropertyServiceDbContext _context;
    private readonly ILogger<DatabaseSeeder> _logger;

    public DatabaseSeeder(
        PropertyServiceDbContext context,
        ILogger<DatabaseSeeder> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task SeedAsync(CancellationToken ct = default)
    {
        // PropertyService uses existing Property table from datum_api
        // No initial seeding required - properties are managed through the existing system
        _logger.LogInformation("PropertyService database seeding completed (no seed data required)");
        await Task.CompletedTask;
    }
}

