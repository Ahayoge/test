using InpadStoreServer.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InpadStoreServer.Context.EntityTypeConfigurations.ConsumerConfig;

public class MaxMismatchFactorGroupConfiguration : IEntityTypeConfiguration<MaxMismatchFactorGroup>
{
    public void Configure(EntityTypeBuilder<MaxMismatchFactorGroup> builder)
    {
        builder.ToTable("max_mismatch_factor_group");
        
        builder.Property(x => x.Name).IsRequired().HasMaxLength(255);
        builder.Property(x => x.ConsumerGroup).IsRequired();
    }
}