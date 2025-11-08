using InpadStoreServer.Domain.WarmAggregate;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InpadStoreServer.Context.EntityTypeConfigurations.WarmSubjectConfigurations;

public class WarmSectionConfiguration : IEntityTypeConfiguration<WarmSection>
{
    public void Configure(EntityTypeBuilder<WarmSection> builder)
    {
        builder.ToTable("warm_section");

        builder.Property(x => x.Name).IsRequired().HasMaxLength(255);
        builder.Property(x => x.Floors).IsRequired();
        
        builder.HasMany(x => x.HeatConsumers)
            .WithOne(x => x.WarmSection)
            .HasForeignKey(x => x.WarmSectionId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasMany(x => x.VentilationConsumers)
            .WithOne(x => x.WarmSection)
            .HasForeignKey(x => x.WarmSectionId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasMany(x => x.HotWaterSupplyConsumers)
            .WithOne(x => x.WarmSection)
            .HasForeignKey(x => x.WarmSectionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}