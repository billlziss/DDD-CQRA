using ContentService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ContentService.Infrastructure.EntityConfigurations;

public class ContactFormSubmissionEntityConfiguration : IEntityTypeConfiguration<ContactFormSubmission>
{
    public void Configure(EntityTypeBuilder<ContactFormSubmission> builder)
    {
        builder.ToTable("ContactFormSubmissions", t => t.HasTrigger("ContactFormSubmissions_Trigger"));

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id).HasColumnName("Id");
        builder.Property(e => e.FirstName).HasColumnName("FirstName").HasMaxLength(50).IsRequired();
        builder.Property(e => e.LastName).HasColumnName("LastName").HasMaxLength(50).IsRequired();
        builder.Property(e => e.Phone).HasColumnName("Phone").HasMaxLength(20);
        builder.Property(e => e.Email).HasColumnName("Email").HasMaxLength(100).IsRequired();
        builder.Property(e => e.Subject).HasColumnName("Subject").HasMaxLength(200);
        builder.Property(e => e.Message).HasColumnName("Message");
        builder.Property(e => e.FilePath).HasColumnName("FilePath").HasMaxLength(1000);
        builder.Property(e => e.FileName).HasColumnName("FileName").HasMaxLength(255);
        builder.Property(e => e.FileMimeType).HasColumnName("FileMimeType").HasMaxLength(100);
        builder.Property(e => e.IpAddress).HasColumnName("IpAddress").HasMaxLength(50);
        builder.Property(e => e.UserAgent).HasColumnName("UserAgent").HasMaxLength(500);
        builder.Property(e => e.ConfigurationId).HasColumnName("ConfigurationId");
        builder.Property(e => e.CreatedDate).HasColumnName("CreatedDate");
        builder.Property(e => e.LastModifiedAt).HasColumnName("LastModifiedAt");

        // Performance: Add indexes for frequently queried fields
        builder.HasIndex(e => e.Email); // Index for email lookups
        builder.HasIndex(e => e.ConfigurationId); // Index for configuration-based queries
        builder.HasIndex(e => new { e.ConfigurationId, e.CreatedDate }); // Composite index for filtered date queries
        builder.HasIndex(e => e.CreatedDate); // Index for date-based sorting/filtering
    }
}

