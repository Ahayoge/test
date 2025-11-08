using InpadStoreServer.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InpadStoreServer.Context.EntityTypeConfigurations.ConsumerConfig;

public class SectionConfiguration : IEntityTypeConfiguration<Section>
{
    public void Configure(EntityTypeBuilder<Section> builder)
    {
        builder.ToTable("sections");
 
        builder.Property(x => x.Name).IsRequired().HasMaxLength(1000);

        builder.Property(x => x.PowerLimit).HasDefaultValue(0);

        builder.Ignore(x => x.Inputs);
        builder.Ignore(x => x.EmergencyInputs);
        
        builder.HasMany(x => x.Consumers)
            .WithOne(x => x.Section)
            .HasForeignKey(x => x.SectionId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}