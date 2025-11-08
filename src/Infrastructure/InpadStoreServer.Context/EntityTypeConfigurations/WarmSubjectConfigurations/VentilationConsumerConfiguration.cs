using InpadStoreServer.Domain.WarmAggregate;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InpadStoreServer.Context.EntityTypeConfigurations.WarmSubjectConfigurations;

public class VentilationConsumerConfiguration : IEntityTypeConfiguration<VentilationConsumer>
{
    public void Configure(EntityTypeBuilder<VentilationConsumer> builder)
    {
        builder.ToTable("ventilation_consumers");
        
        builder.Property(x => x.Name).IsRequired().HasMaxLength(255);
        builder.Property(x => x.CustomName).IsRequired().HasMaxLength(1024);
    }
}