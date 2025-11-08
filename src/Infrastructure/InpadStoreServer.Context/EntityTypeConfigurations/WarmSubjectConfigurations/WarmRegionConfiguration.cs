using InpadStoreServer.Domain.WarmAggregate;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InpadStoreServer.Context.EntityTypeConfigurations.WarmSubjectConfigurations;

public class WarmRegionConfiguration : IEntityTypeConfiguration<WarmRegion>
{
    public void Configure(EntityTypeBuilder<WarmRegion> builder)
    {
        builder.ToTable("warm_regions");
        
        builder.Property(x => x.Name).IsRequired().HasMaxLength(255);
        builder.Property(x => x.Temperature).IsRequired();
        builder.Property(x => x.State).IsRequired().HasMaxLength(255);
    }
}