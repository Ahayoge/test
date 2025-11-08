using System.Linq.Expressions;
using InpadStoreServer.Domain;
using InpadStoreServer.Infrastructure.Abstraction.Repositories;
using Microsoft.EntityFrameworkCore;

namespace InpadStoreServer.Context.Repositories;

public class ConsumerRepository(AppDbContext appDbContext) : BaseRepository<Consumer>(appDbContext), IConsumerRepository
{
    private readonly AppDbContext _appDbContext = appDbContext;

    public override async Task<Consumer?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _appDbContext.Consumers
            .Include(x => x.Section)
            .FirstOrDefaultAsync(x => x.Uid == id, cancellationToken: cancellationToken)
            .ConfigureAwait(false);
    }

    public async Task<Consumer?> GetBy(Expression<Func<Consumer, bool>> predicate)
    {
        return await _appDbContext.Consumers
            .Where(predicate)
            .FirstOrDefaultAsync().ConfigureAwait(false);
    }
}