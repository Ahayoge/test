using InpadStoreServer.Domain.WarmAggregate;
using InpadStoreServer.Infrastructure.Abstraction.Repositories;

namespace InpadStoreServer.Context.Repositories;

public class HotWaterSupplyConsumerRepository(AppDbContext context)
    : BaseRepository<HotWaterSupplyConsumer>(context), IHotWaterSupplyConsumerRepository;