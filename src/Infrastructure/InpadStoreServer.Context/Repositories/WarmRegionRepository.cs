using InpadStoreServer.Domain.WarmAggregate;
using InpadStoreServer.Infrastructure.Abstraction.Repositories;

namespace InpadStoreServer.Context.Repositories;

public class WarmRegionRepository(AppDbContext context) : BaseRepository<WarmRegion>(context), IWarmRegionRepository;