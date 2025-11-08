using InpadStoreServer.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InpadStoreServer.Context.EntityTypeConfigurations.ConsumerConfig;

public class ConsumerConfiguration : IEntityTypeConfiguration<Consumer>
{
    public void Configure(EntityTypeBuilder<Consumer> builder)
    {
        builder.ToTable("consumers");

        builder.Property(x => x.Name).IsRequired().HasMaxLength(500);
        builder.Property(x => x.CustomName).HasMaxLength(1000);
        builder.Property(x => x.Quantity).IsRequired();
        builder.Property(x => x.CorrectionFactor).IsRequired();
        builder.Property(x => x.DemandFactor).IsRequired();
        builder.Property(x => x.Cosj).IsRequired();
        builder.Property(x => x.Tgj).IsRequired();
        builder.Property(x => x.MeasureUnit).IsRequired().HasMaxLength(1000);
    }
}