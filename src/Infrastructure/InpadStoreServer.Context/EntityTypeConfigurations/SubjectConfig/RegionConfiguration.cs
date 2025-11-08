using InpadStoreServer.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InpadStoreServer.Context.EntityTypeConfigurations.SubjectConfig;

public class RegionConfiguration : IEntityTypeConfiguration<Region>
{
    public void Configure(EntityTypeBuilder<Region> builder)
    {
        builder.ToTable("regions");

        builder.Property(x => x.Name).IsRequired().HasMaxLength(255);
        builder.Property(x => x.CorrectionFactor).IsRequired();
        builder.Property(x => x.DisplayName).IsRequired().HasMaxLength(500);
    }
}