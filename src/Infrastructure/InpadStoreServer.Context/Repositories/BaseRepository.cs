using System.Linq.Expressions;
using InpadStoreServer.Domain.Common;
using InpadStoreServer.Infrastructure.Abstraction.Repositories;
using Microsoft.EntityFrameworkCore;

namespace InpadStoreServer.Context.Repositories;

public abstract class BaseRepository<TModel>(AppDbContext context) : IBaseRepository<TModel, Guid>
    where TModel : BaseEntity
{
    private DbSet<TModel> Items => context.Set<TModel>();
    
    public IQueryable<TModel> GetAll()
    {
        return Items.AsQueryable();
    }

    public IQueryable<TModel> GetAll(Expression<Func<TModel, bool>> predicate)
    {
        return Items.AsQueryable().Where(predicate);
    }

    public virtual Task<TModel?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return Items.FirstOrDefaultAsync(x => x.Uid == id, cancellationToken);
    }
    
    public void Insert(TModel model)
    {
        Items.Add(model);
    }

    public void Update(TModel model)
    {
        Items.Update(model);
    }

    public void Delete(TModel model)
    {
        Items.Remove(model);
    }
    
    public Task DeleteByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return Items
            .Where(x => x.Uid == id)
            .ExecuteDeleteAsync(cancellationToken: cancellationToken);
    }

    public async Task SaveChangesAsync()
    {
        await context.SaveChangesAsync();
    }
}