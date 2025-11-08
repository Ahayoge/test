using InpadStoreServer.Domain.WarmAggregate;
using InpadStoreServer.Infrastructure.Abstraction.Repositories;
using Microsoft.EntityFrameworkCore;

namespace InpadStoreServer.Context.Repositories;

public class WarmSectionRepository(AppDbContext context) : BaseRepository<WarmSection>(context), IWarmSectionRepository
{
    private readonly AppDbContext _context = context;

    public override Task<WarmSection?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return _context.WarmSections
            .Include(x => x.HeatConsumers)
            .Include(x => x.HotWaterSupplyConsumers)
            .Include(x => x.VentilationConsumers)
            .FirstOrDefaultAsync(x => x.Uid == id, cancellationToken);
    }
}