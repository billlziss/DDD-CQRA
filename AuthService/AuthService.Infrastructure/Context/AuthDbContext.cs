using AuthService.Domain.Entities;
using AuthService.Infrastructure.Configurations;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace AuthService.Infrastructure.Context;

/// <summary>
/// EF Core DbContext for AuthService.
/// Uses IEntityTypeConfiguration pattern for entity configurations (applied via ApplyConfigurationsFromAssembly).
/// </summary>
public class AuthDbContext : IdentityDbContext<User, IdentityRole<int>, int>
{
    public AuthDbContext(DbContextOptions<AuthDbContext> options) : base(options)
    {
    }

    public DbSet<AuthToken> AuthTokens { get; set; }
    public DbSet<Configuration> Configurations { get; set; }
    public DbSet<UserContactMapping> UserContactMappings { get; set; }
    public DbSet<UserOtpCheck> UserOtpChecks { get; set; }
    public DbSet<UserOtpCheckHistory> UserOtpCheckHistories { get; set; }
    public DbSet<EmailOtpVerification> EmailOtpVerifications { get; set; }
    public DbSet<UserVerification> UserVerifications { get; set; }
    public DbSet<UserAddressDetails> UserAddressDetails { get; set; }
    public DbSet<PasswordReset> PasswordResets { get; set; }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Apply all IEntityTypeConfiguration<T> configurations from this assembly
        // This automatically loads UserConfiguration, AuthTokenConfiguration, and ConfigurationConfiguration
        builder.ApplyConfigurationsFromAssembly(typeof(AuthDbContext).Assembly);

        // Configure Identity tables (using static method since they're not domain entities)
        IdentityTablesConfiguration.ConfigureIdentityTables(builder);
    }
}

