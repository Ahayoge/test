using InpadStoreServer.Domain;
using InpadStoreServer.Infrastructure.Abstraction.Repositories;

namespace InpadStoreServer.Context.Repositories;

public class RegionRepository(AppDbContext context) : BaseRepository<Region>(context), IRegionRepository;