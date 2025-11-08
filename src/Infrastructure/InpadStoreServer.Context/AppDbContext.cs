using InpadStoreServer.Domain;
using InpadStoreServer.Domain.WarmAggregate;
using InpadStoreServer.Infrastructure.Abstraction.Context;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace InpadStoreServer.Context;

public class AppDbContext : IdentityDbContext<User,  UserRole, Guid>, IAppDbContext
{
    public DbSet<Subject> Subjects { get; set; }
    public DbSet<Region> Regions { get; set; }
    public DbSet<Consumer> Consumers { get; set; }
    public DbSet<Section> Sections { get; set; }
    public DbSet<KnownConsumer> KnownConsumers { get; set; }
    public DbSet<MaxMismatchFactorGroup> MaxMismatchFactorGroups { get; set; }
    public DbSet<License> Licenses { get; set; }
    public DbSet<WarmRegion> WarmRegions { get; set; }
    public DbSet<WarmSection> WarmSections { get; set; }
    public DbSet<WarmSubject> WarmSubjects { get; set; }
    public DbSet<HeatConsumer> HeatConsumers { get; set; }
    public DbSet<VentilationConsumer> VentilationConsumers { get; set; }
    public DbSet<HotWaterSupplyConsumer> HotWaterSupplyConsumers { get; set; }


    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);
    }
    
    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }

    public async Task SaveAsync(CancellationToken cancellationToken = default)
    {
        await SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}