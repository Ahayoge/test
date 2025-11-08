using InpadStoreServer.Infrastructure.Abstraction.Repositories;

namespace InpadStoreServer.Infrastructure.Abstraction.Context;

public interface IUnitOfWork : IDisposable
{
    ISubjectRepository SubjectRepository { get; }
    IRegionRepository RegionRepository { get; }
    IKnownConsumerRepository KnownConsumerRepository { get; }
    IConsumerRepository ConsumerRepository { get; }
    ISectionRepository SectionRepository { get; }
    IMaxMismatchFactorGroupRepository MaxMismatchFactorGroupRepository { get; }
    ILicenseRepository LicenseRepository { get; }
    IWarmRegionRepository WarmRegionRepository { get; }
    IWarmSubjectRepository WarmSubjectRepository { get; }
    IWarmSectionRepository WarmSectionRepository { get; }
    IHotWaterSupplyConsumerRepository HotWaterSupplyConsumerRepository { get; }
    IHeatConsumerRepository HeatConsumerRepository { get; }
    IVentilationConsumerRepository VentilationConsumerRepository { get; }
    
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}