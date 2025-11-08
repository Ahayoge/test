using InpadStoreServer.Domain.WarmAggregate;
using InpadStoreServer.Infrastructure.Abstraction.Repositories;

namespace InpadStoreServer.Context.Repositories;

public class VentilationConsumerRepository(AppDbContext context) 
    : BaseRepository<VentilationConsumer>(context), IVentilationConsumerRepository;