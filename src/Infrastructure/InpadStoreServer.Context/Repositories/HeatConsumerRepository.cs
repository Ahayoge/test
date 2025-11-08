using InpadStoreServer.Domain.WarmAggregate;
using InpadStoreServer.Infrastructure.Abstraction.Repositories;

namespace InpadStoreServer.Context.Repositories;

public class HeatConsumerRepository(AppDbContext context) : BaseRepository<HeatConsumer>(context), IHeatConsumerRepository;