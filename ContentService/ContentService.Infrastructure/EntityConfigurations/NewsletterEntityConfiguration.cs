using ContentService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ContentService.Infrastructure.EntityConfigurations;

public class NewsletterEntityConfiguration : IEntityTypeConfiguration<Newsletter>
{
    public void Configure(EntityTypeBuilder<Newsletter> builder)
    {
        builder.ToTable("Newsletters", t => t.HasTrigger("Newsletters_Trigger"));

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id).HasColumnName("Id");
        builder.Property(e => e.Email).HasColumnName("Email").HasMaxLength(255).IsRequired();
        builder.Property(e => e.UserId).HasColumnName("UserId");
        builder.Property(e => e.RequestIp).HasColumnName("RequestIp").HasMaxLength(50);
        builder.Property(e => e.CreatedDate).HasColumnName("CreatedDate");
        builder.Property(e => e.CreatedAt).HasColumnName("CreatedAt");
        builder.Property(e => e.UpdatedAt).HasColumnName("UpdatedAt");
        builder.Property(e => e.LastModifiedAt).HasColumnName("LastModifiedAt");

        // Performance: Add indexes for frequently queried fields
        builder.HasIndex(e => e.Email).IsUnique(); // Unique index for email lookups
        builder.HasIndex(e => e.UserId); // Index for user-based queries
        builder.HasIndex(e => new { e.Email, e.CreatedDate }); // Composite index for email + date queries
    }
}

