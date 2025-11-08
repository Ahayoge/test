using InpadStoreServer.Domain.WarmAggregate;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InpadStoreServer.Context.EntityTypeConfigurations.WarmSubjectConfigurations;

public class HeatConsumerConfiguration : IEntityTypeConfiguration<HeatConsumer>
{
    public void Configure(EntityTypeBuilder<HeatConsumer> builder)
    {
        builder.ToTable("heat_consumers");
        
        builder.Property(x => x.Name).IsRequired().HasMaxLength(255);
        builder.Property(x => x.CustomName).IsRequired().HasMaxLength(1024);
    }
}