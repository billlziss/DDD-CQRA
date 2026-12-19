using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using UserDirectoryService.Infrastructure.Entities;

namespace UserDirectoryService.Infrastructure.Configurations;

public class UserContactMappingReadModelConfiguration : IEntityTypeConfiguration<UserContactMappingReadModel>
{
    public void Configure(EntityTypeBuilder<UserContactMappingReadModel> builder)
    {
        builder.ToTable("UserContactMapping");
        builder.HasKey(u => u.Id);

        builder.Property(u => u.UserId).IsRequired();
        builder.Property(u => u.UserTypeId).IsRequired(false);
        builder.Property(u => u.Status).IsRequired();
        builder.Property(u => u.ConfigurationId).IsRequired(false);
    }
}
