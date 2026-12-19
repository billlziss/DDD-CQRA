using Microsoft.EntityFrameworkCore;
using UserDirectoryService.Infrastructure.Entities;

namespace UserDirectoryService.Infrastructure.Context;

/// <summary>
/// Read-only EF Core DbContext for UserDirectoryService.
/// Connects to the same datum_api database as AuthService but maps only the tables
/// needed for agent directory queries: Users, UserContactMapping, UserAddressDetails.
/// No IdentityDbContext dependency — uses plain entity classes with manual column mappings.
/// </summary>
public class UserDirectoryDbContext : DbContext
{
    public UserDirectoryDbContext(DbContextOptions<UserDirectoryDbContext> options) : base(options) { }

    public DbSet<UserReadModel> Users => Set<UserReadModel>();
    public DbSet<UserContactMappingReadModel> UserContactMappings => Set<UserContactMappingReadModel>();
    public DbSet<UserAddressDetailsReadModel> UserAddressDetails => Set<UserAddressDetailsReadModel>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(UserDirectoryDbContext).Assembly);
    }
}
