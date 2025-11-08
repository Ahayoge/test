using InpadStoreServer.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InpadStoreServer.Context.EntityTypeConfigurations.UserConfig;

public class LicenseConfiguration : IEntityTypeConfiguration<License>
{
    public void Configure(EntityTypeBuilder<License> builder)
    {
        builder.ToTable("licenses");
        
        builder.Property(x => x.Key).IsRequired();
        builder.Property(x => x.UserId).IsRequired();
        builder.Property(x => x.LicenseStatus).IsRequired();
        builder.Property(x => x.LicenseType).IsRequired();
        builder.Property(x => x.ExpiredAt).IsRequired();
    }
}