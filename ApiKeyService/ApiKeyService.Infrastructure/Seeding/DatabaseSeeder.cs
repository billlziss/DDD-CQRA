using ApiKeyService.Domain.Entities;
using ApiKeyService.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace ApiKeyService.Infrastructure.Seeding;

/// <summary>
/// Seeds initial data required for the ApiKeyService to function.
/// Seeds: ScopeActions, ScopeResources, ScopeDefinitions
/// </summary>
public interface IDatabaseSeeder
{
    Task SeedAsync(CancellationToken ct = default);
}

public class DatabaseSeeder : IDatabaseSeeder
{
    private readonly ApiKeyServiceDbContext _context;
    private readonly ILogger<DatabaseSeeder> _logger;

    public DatabaseSeeder(
        ApiKeyServiceDbContext context,
        ILogger<DatabaseSeeder> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task SeedAsync(CancellationToken ct = default)
    {
        await SeedScopeActionsAsync(ct);
        await SeedScopeResourcesAsync(ct);
        await SeedScopeDefinitionsAsync(ct);
    }

    private async Task SeedScopeActionsAsync(CancellationToken ct)
    {
        if (await _context.ScopeActions.AnyAsync(ct))
        {
            _logger.LogInformation("ScopeActions already seeded, skipping");
            return;
        }

        var actions = new[]
        {
            ScopeAction.Create("read", "Read", "Permission to read/view resources", 1),
            ScopeAction.Create("write", "Write", "Permission to create/update resources", 2),
            ScopeAction.Create("delete", "Delete", "Permission to delete resources", 3),
            ScopeAction.Create("manage", "Manage", "Full management permissions", 4)
        };

        _context.ScopeActions.AddRange(actions);
        await _context.SaveChangesAsync(ct);
        _logger.LogInformation("Seeded {Count} scope actions", actions.Length);
    }

    private async Task SeedScopeResourcesAsync(CancellationToken ct)
    {
        if (await _context.ScopeResources.AnyAsync(ct))
        {
            _logger.LogInformation("ScopeResources already seeded, skipping");
            return;
        }

        var resources = new[]
        {
            ScopeResource.Create("apikeys", "API Keys", "API key management", 1),
            ScopeResource.Create("scopes", "Scopes", "Scope definition management", 2),
            ScopeResource.Create("endpoints", "Endpoints", "Endpoint-scope mapping management", 3),
            ScopeResource.Create("users", "Users", "User management", 4)
        };

        _context.ScopeResources.AddRange(resources);
        await _context.SaveChangesAsync(ct);
        _logger.LogInformation("Seeded {Count} scope resources", resources.Length);
    }

    private async Task SeedScopeDefinitionsAsync(CancellationToken ct)
    {
        if (await _context.ScopeDefinitions.AnyAsync(ct))
        {
            _logger.LogInformation("ScopeDefinitions already seeded, skipping");
            return;
        }

        // Get seeded actions and resources
        var readAction = await _context.ScopeActions.FirstAsync(a => a.Code == "read", ct);
        var writeAction = await _context.ScopeActions.FirstAsync(a => a.Code == "write", ct);
        var deleteAction = await _context.ScopeActions.FirstAsync(a => a.Code == "delete", ct);
        var manageAction = await _context.ScopeActions.FirstAsync(a => a.Code == "manage", ct);

        var apiKeysResource = await _context.ScopeResources.FirstAsync(r => r.Code == "apikeys", ct);
        var scopesResource = await _context.ScopeResources.FirstAsync(r => r.Code == "scopes", ct);
        var endpointsResource = await _context.ScopeResources.FirstAsync(r => r.Code == "endpoints", ct);
        var usersResource = await _context.ScopeResources.FirstAsync(r => r.Code == "users", ct);

        var definitions = new[]
        {
            // API Keys scopes
            ScopeDefinition.Create(readAction.Id, apiKeysResource.Id, "read", "apikeys", "Read API keys", null),
            ScopeDefinition.Create(writeAction.Id, apiKeysResource.Id, "write", "apikeys", "Create/update API keys", null),
            ScopeDefinition.Create(deleteAction.Id, apiKeysResource.Id, "delete", "apikeys", "Delete API keys", null),
            ScopeDefinition.Create(manageAction.Id, apiKeysResource.Id, "manage", "apikeys", "Full API key management", null),
            
            // Scopes scopes
            ScopeDefinition.Create(readAction.Id, scopesResource.Id, "read", "scopes", "Read scope definitions", null),
            ScopeDefinition.Create(manageAction.Id, scopesResource.Id, "manage", "scopes", "Manage scope definitions", null),
            
            // Endpoints scopes
            ScopeDefinition.Create(readAction.Id, endpointsResource.Id, "read", "endpoints", "Read endpoint mappings", null),
            ScopeDefinition.Create(manageAction.Id, endpointsResource.Id, "manage", "endpoints", "Manage endpoint mappings", null),
            
            // Users scopes
            ScopeDefinition.Create(readAction.Id, usersResource.Id, "read", "users", "Read user information", null),
            ScopeDefinition.Create(manageAction.Id, usersResource.Id, "manage", "users", "Manage users", null)
        };

        _context.ScopeDefinitions.AddRange(definitions);
        await _context.SaveChangesAsync(ct);
        _logger.LogInformation("Seeded {Count} scope definitions", definitions.Length);
    }
}

