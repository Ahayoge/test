using System.Linq.Expressions;
using InpadStoreServer.Domain;
using InpadStoreServer.Infrastructure.Abstraction.Repositories;
using Microsoft.EntityFrameworkCore;

namespace InpadStoreServer.Context.Repositories;

public class KnownConsumerRepository(AppDbContext appDbContext) : BaseRepository<KnownConsumer>(appDbContext), IKnownConsumerRepository
{
    private readonly AppDbContext _appDbContext = appDbContext;

    public async Task<KnownConsumer?> GetBy(Expression<Func<KnownConsumer, bool>> predicate)
    {
        return await _appDbContext.KnownConsumers.FirstOrDefaultAsync(predicate).ConfigureAwait(false);
    }
}