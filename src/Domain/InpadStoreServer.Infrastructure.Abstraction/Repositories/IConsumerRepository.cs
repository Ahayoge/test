using System.Linq.Expressions;
using InpadStoreServer.Domain;

namespace InpadStoreServer.Infrastructure.Abstraction.Repositories;

public interface IConsumerRepository : IBaseRepository<Consumer, Guid>
{
    Task<Consumer?> GetBy(Expression<Func<Consumer, bool>> predicate);
}