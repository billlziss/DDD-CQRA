using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PropertyService.Domain.Entities;

namespace PropertyService.Infrastructure.EntityConfigurations;

public class TourRequestEntityConfiguration : IEntityTypeConfiguration<TourRequest>
{
    public void Configure(EntityTypeBuilder<TourRequest> builder)
    {
        builder.ToTable("TourRequests");

        builder.HasKey(e => e.Id);
        builder.Property(e => e.Id).HasColumnName("Id");

        builder.Property(e => e.PropertyId).IsRequired();
        builder.Property(e => e.UserId);
        builder.Property(e => e.Name).IsRequired().HasMaxLength(200);
        builder.Property(e => e.Email).IsRequired().HasMaxLength(255);
        builder.Property(e => e.Subject).IsRequired().HasMaxLength(500);
        builder.Property(e => e.Message);
        builder.Property(e => e.IpAddress).HasMaxLength(50);
        builder.Property(e => e.CreatedDate).IsRequired();
        builder.Property(e => e.LastModifiedAt).IsRequired();

        // Add indexes for performance
        builder.HasIndex(e => e.PropertyId);
        builder.HasIndex(e => e.UserId);
        builder.HasIndex(e => e.CreatedDate);
        builder.HasIndex(e => new { e.PropertyId, e.CreatedDate });
    }
}

