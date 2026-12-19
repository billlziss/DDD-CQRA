using ContentService.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ContentService.Infrastructure.EntityConfigurations;

public class InsightPageAccessEntityConfiguration : IEntityTypeConfiguration<InsightPageAccess>
{
    public void Configure(EntityTypeBuilder<InsightPageAccess> builder)
    {
        builder.ToTable("InsightPageAccess", t => t.HasTrigger("InsightPageAccess_Trigger"));

        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id).HasColumnName("Id");
        builder.Property(e => e.IndustryRoleId);
        builder.Property(e => e.UserId);
        builder.Property(e => e.Email).HasMaxLength(255);
        builder.Property(e => e.Access);
        builder.Property(e => e.HasDefaultAccess);
        builder.Property(e => e.ConfigurationId);
        builder.Property(e => e.ApprovedBy);
        builder.Property(e => e.ApprovedDate);
        builder.Property(e => e.RejectedBy);
        builder.Property(e => e.RejectedDate);
        builder.Property(e => e.CreatedBy);
        builder.Property(e => e.CreatedDate);
        builder.Property(e => e.UpdatedBy);
        builder.Property(e => e.UpdatedDate);
        builder.Property(e => e.LastModifiedAt);
    }
}
