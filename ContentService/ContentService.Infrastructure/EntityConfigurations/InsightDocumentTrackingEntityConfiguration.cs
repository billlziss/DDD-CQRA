using ContentService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ContentService.Infrastructure.EntityConfigurations;

public class InsightDocumentTrackingEntityConfiguration : IEntityTypeConfiguration<InsightDocumentTracking>
{
    public void Configure(EntityTypeBuilder<InsightDocumentTracking> builder)
    {
        // HasTrigger instructs EF Core not to use the OUTPUT clause on INSERT/UPDATE,
        // which is incompatible with SQL Server tables that have database triggers.
        builder.ToTable("InsightDocumentTracking", t => t.HasTrigger("InsightDocumentTracking_Trigger"));

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id).HasColumnName("Id");
        builder.Property(e => e.UserId);
        builder.Property(e => e.InsightId);
        builder.Property(e => e.UserIP).HasMaxLength(100);
        builder.Property(e => e.DateEntered);
        builder.Property(e => e.LastModifiedAt);
        builder.Property(e => e.ConfigurationId);
        builder.Property(e => e.HostedConfigurationId);
    }
}
