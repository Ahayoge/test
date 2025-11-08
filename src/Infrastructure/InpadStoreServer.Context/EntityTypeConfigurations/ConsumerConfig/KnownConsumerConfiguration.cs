using InpadStoreServer.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InpadStoreServer.Context.EntityTypeConfigurations.ConsumerConfig;

public class KnownConsumerConfiguration : IEntityTypeConfiguration<KnownConsumer>
{
    public void Configure(EntityTypeBuilder<KnownConsumer> builder)
    {
        builder.ToTable("known_consumers");

        builder.Property(x => x.Name).IsRequired().HasMaxLength(1000);
        builder.Property(x => x.InstalledCapacityPerUnit).IsRequired();
        builder.Property(x => x.Cosj).IsRequired();
        builder.Property(x => x.PowerMeasureUnit).IsRequired().HasMaxLength(1000);
        builder.Property(x => x.QuantityMeasureUnit).IsRequired().HasMaxLength(1000);
    }
}