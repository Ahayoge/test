using System.Linq.Expressions;
using InpadStoreServer.Domain.Common;

namespace InpadStoreServer.Infrastructure.Abstraction.Repositories;

public interface IBaseRepository<TModel, in TKey> 
    where TModel : BaseEntity
{
    IQueryable<TModel> GetAll();
    IQueryable<TModel> GetAll(Expression<Func<TModel, bool>> predicate);
    Task<TModel?> GetByIdAsync(TKey id, CancellationToken cancellationToken = default);
    void Insert(TModel model);
    void Update(TModel model);
    void Delete(TModel model);
    Task DeleteByIdAsync(TKey id, CancellationToken cancellationToken = default);
    Task SaveChangesAsync();
}