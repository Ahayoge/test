using InpadStoreServer.Domain.WarmAggregate;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InpadStoreServer.Context.EntityTypeConfigurations.WarmSubjectConfigurations;

public class WarmSubjectConfigurations : IEntityTypeConfiguration<WarmSubject>
{
    public void Configure(EntityTypeBuilder<WarmSubject> builder)
    {
        builder.ToTable("warm_subjects");
        
        builder.Property(x => x.Name).IsRequired().HasMaxLength(255);
        builder.Property(x => x.Region).IsRequired().HasMaxLength(255);
        builder.Property(x => x.Customer).HasMaxLength(255);
        builder.Property(x => x.Temperature).IsRequired();
        
        builder.HasMany(x => x.Sections)
            .WithOne(x => x.Subject)
            .HasForeignKey(x => x.SubjectId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}