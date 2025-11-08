using InpadStoreServer.Domain.WarmAggregate;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InpadStoreServer.Context.EntityTypeConfigurations.WarmSubjectConfigurations;

public class HotWaterSupplyConsumerConfiguration : IEntityTypeConfiguration<HotWaterSupplyConsumer>
{
    public void Configure(EntityTypeBuilder<HotWaterSupplyConsumer> builder)
    {
        builder.ToTable("hot_water_supply_consumers");
        
        builder.Property(x => x.Name).IsRequired().HasMaxLength(255);
        builder.Property(x => x.CustomName).IsRequired().HasMaxLength(1024);
    }
}