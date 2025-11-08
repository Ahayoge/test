using InpadStoreServer.Domain;
using InpadStoreServer.Domain.WarmAggregate;
using Microsoft.EntityFrameworkCore;

namespace InpadStoreServer.Infrastructure.Abstraction.Context;

public interface IAppDbContext : IDisposable
{
    DbSet<User> Users { get; set; }
    DbSet<Subject> Subjects { get; set; }
    DbSet<Region> Regions { get; set; }
    DbSet<Consumer> Consumers { get; set; }
    DbSet<Section> Sections { get; set; }
    DbSet<KnownConsumer> KnownConsumers { get; set; }
    DbSet<MaxMismatchFactorGroup> MaxMismatchFactorGroups { get; set; }
    DbSet<License> Licenses { get; set; }
    DbSet<WarmRegion> WarmRegions { get; set; }
    DbSet<WarmSection> WarmSections { get; set; }
    DbSet<WarmSubject> WarmSubjects { get; set; }
    DbSet<HeatConsumer> HeatConsumers { get; set; }
    DbSet<VentilationConsumer> VentilationConsumers { get; set; }
    DbSet<HotWaterSupplyConsumer> HotWaterSupplyConsumers { get; set; }

    Task SaveAsync(CancellationToken cancellationToken = default);
}