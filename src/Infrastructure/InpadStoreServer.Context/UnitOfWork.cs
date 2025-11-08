using InpadStoreServer.Infrastructure.Abstraction.Context;
using InpadStoreServer.Infrastructure.Abstraction.Repositories;

namespace InpadStoreServer.Context;

public class UnitOfWork(
    AppDbContext context,
    Lazy<ISubjectRepository> lazySubjectRepository,
    Lazy<IRegionRepository> lazyRegionRepository,
    Lazy<IKnownConsumerRepository> lazyKnowConsumerRepository,
    Lazy<IConsumerRepository> lazyConsumerRepository,
    Lazy<ISectionRepository> lazyInputDeviceRepository,
    Lazy<IMaxMismatchFactorGroupRepository> lazyMaxMismatchFactorGroupRepository,
    Lazy<ILicenseRepository> lazyLicenseRepository,
    Lazy<IWarmRegionRepository> lazyWarmRegionRepository,
    Lazy<IWarmSubjectRepository> lazyWarmSubjectRepository,
    Lazy<IWarmSectionRepository> lazyWarmSectionRepository,
    Lazy<IHotWaterSupplyConsumerRepository> lazyHotWaterSupplyConsumerRepository,
    Lazy<IHeatConsumerRepository> lazyHeatConsumerRepository,
    Lazy<IVentilationConsumerRepository> lazyVentilationConsumerRepository)
    : IUnitOfWork
{
    public ISubjectRepository SubjectRepository => lazySubjectRepository.Value;
    public IRegionRepository RegionRepository => lazyRegionRepository.Value;
    public IKnownConsumerRepository KnownConsumerRepository => lazyKnowConsumerRepository.Value;
    public IConsumerRepository ConsumerRepository => lazyConsumerRepository.Value;
    public ISectionRepository SectionRepository => lazyInputDeviceRepository.Value;
    public IMaxMismatchFactorGroupRepository MaxMismatchFactorGroupRepository => lazyMaxMismatchFactorGroupRepository.Value;
    public ILicenseRepository LicenseRepository => lazyLicenseRepository.Value;
    public IWarmRegionRepository WarmRegionRepository => lazyWarmRegionRepository.Value;
    public IWarmSubjectRepository WarmSubjectRepository => lazyWarmSubjectRepository.Value;
    public IWarmSectionRepository WarmSectionRepository => lazyWarmSectionRepository.Value;
    public IHotWaterSupplyConsumerRepository HotWaterSupplyConsumerRepository => lazyHotWaterSupplyConsumerRepository.Value;
    public IHeatConsumerRepository HeatConsumerRepository => lazyHeatConsumerRepository.Value;
    public IVentilationConsumerRepository VentilationConsumerRepository => lazyVentilationConsumerRepository.Value;

    public async Task SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await context.SaveAsync(cancellationToken);
    }
    
    public void Dispose()
    {
        context.Dispose();
    }
}