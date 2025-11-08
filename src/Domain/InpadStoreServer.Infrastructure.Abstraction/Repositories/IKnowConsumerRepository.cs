using System.Linq.Expressions;
using InpadStoreServer.Domain;

namespace InpadStoreServer.Infrastructure.Abstraction.Repositories;

public interface IKnownConsumerRepository : IBaseRepository<KnownConsumer, Guid>
{
    Task<KnownConsumer?> GetBy(Expression<Func<KnownConsumer, bool>> predicate);
}