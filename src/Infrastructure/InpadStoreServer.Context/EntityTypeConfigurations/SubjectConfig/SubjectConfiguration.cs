using InpadStoreServer.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InpadStoreServer.Context.EntityTypeConfigurations.SubjectConfig;

public class SubjectConfiguration : IEntityTypeConfiguration<Subject>
{
    public void Configure(EntityTypeBuilder<Subject> builder)
    {
        builder.ToTable("subjects");

        builder.Property(x => x.Name).IsRequired().HasMaxLength(1000);
        builder.Property(x => x.Description).HasMaxLength(1000);
        builder.Property(x => x.Customer).IsRequired().HasMaxLength(1000);
        builder.Property(x => x.CorrectionFactor).IsRequired();
        builder.Property(x => x.Region).HasMaxLength(1000).IsRequired();
        builder.Property(x => x.TotalArea).IsRequired();

        builder.HasMany(x => x.Sections)
            .WithOne(x => x.Subject)
            .HasForeignKey(x => x.SubjectId)
            .OnDelete(DeleteBehavior.Cascade);
        
        builder.HasMany(x => x.CustomConsumers)
            .WithOne(x => x.Subject)
            .HasForeignKey(x => x.SubjectId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}