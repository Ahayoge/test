using InpadStoreServer.Domain;
using InpadStoreServer.Infrastructure.Abstraction.Repositories;

namespace InpadStoreServer.Context.Repositories;

public class MaxMismatchFactorGroupRepository(AppDbContext context) 
    : BaseRepository<MaxMismatchFactorGroup>(context), IMaxMismatchFactorGroupRepository;