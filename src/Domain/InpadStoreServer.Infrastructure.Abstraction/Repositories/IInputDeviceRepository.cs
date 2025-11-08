using InpadStoreServer.Domain;

namespace InpadStoreServer.Infrastructure.Abstraction.Repositories;

public interface ISectionRepository : IBaseRepository<Section, Guid>
{
    public Task<bool> HasCalculating(Guid sectionId);
}