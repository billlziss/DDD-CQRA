using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AuthService.Infrastructure.Configurations;

/// <summary>
/// EF Core configuration for ASP.NET Core Identity tables.
/// Maps Identity tables to match existing database schema.
/// </summary>
public class IdentityTablesConfiguration
{
    public static void ConfigureIdentityTables(ModelBuilder builder)
    {
        // Configure Identity tables to match existing schema
        // The old app uses AspNet prefix for Identity tables (AspNetRoles, AspNetUserRoles, etc.)
        builder.Entity<IdentityRole<int>>(entity =>
        {
            entity.ToTable("AspNetRoles");
        });

        builder.Entity<IdentityUserRole<int>>(entity =>
        {
            entity.ToTable("AspNetUserRoles");
        });

        builder.Entity<IdentityUserClaim<int>>(entity =>
        {
            entity.ToTable("AspNetUserClaims");
        });

        builder.Entity<IdentityUserLogin<int>>(entity =>
        {
            entity.ToTable("AspNetUserLogins");
        });

        builder.Entity<IdentityRoleClaim<int>>(entity =>
        {
            entity.ToTable("AspNetRoleClaims");
        });

        builder.Entity<IdentityUserToken<int>>(entity =>
        {
            entity.ToTable("AspNetUserTokens");
        });
    }
}


