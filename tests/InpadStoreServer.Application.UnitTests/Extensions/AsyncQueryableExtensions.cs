using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore.Query;

namespace InpadStoreServer.Application.UnitTests.Extensions;

public static class AsyncQueryableExtensions
{
    /// <summary>
    /// Returns the input typed as IQueryable that can be queried asynchronously
    /// </summary>
    /// <typeparam name="TEntity">The item type</typeparam>
    /// <param name="source">The input</param>
    public static IQueryable<TEntity> AsAsyncQueryable<TEntity>(this IEnumerable<TEntity> source)
        => new AsyncQueryable<TEntity>(source ?? throw new ArgumentNullException(nameof(source)));
}

public class AsyncQueryable<TEntity> : EnumerableQuery<TEntity>, IAsyncEnumerable<TEntity>, IQueryable<TEntity>
{
    public AsyncQueryable(IEnumerable<TEntity> enumerable) : base(enumerable) { }

    private AsyncQueryable(Expression expression) : base(expression) { }
    
    public IAsyncEnumerator<TEntity> GetEnumerator() => new AsyncEnumerator(this.AsEnumerable().GetEnumerator());
    
    public IAsyncEnumerator<TEntity> GetAsyncEnumerator(CancellationToken cancellationToken = default) => new AsyncEnumerator(this.AsEnumerable().GetEnumerator());
    
    IQueryProvider IQueryable.Provider => new AsyncQueryProvider(this);

    class AsyncEnumerator(IEnumerator<TEntity> inner) : IAsyncEnumerator<TEntity>
    {
        public TEntity Current => inner.Current;
        
        public ValueTask<bool> MoveNextAsync() => new(inner.MoveNext());
#pragma warning disable CS1998 // Nothing to await
        public async ValueTask DisposeAsync() => inner.Dispose();
#pragma warning restore CS1998
      
        public void Dispose() => inner.Dispose();
    }

    class AsyncQueryProvider : IAsyncQueryProvider
    {
        private readonly IQueryProvider _asyncQueryableExtensions;
        
        internal AsyncQueryProvider(IQueryProvider asyncQueryableExtensions) => _asyncQueryableExtensions = asyncQueryableExtensions;
        
        public IQueryable CreateQuery(Expression expression) => new AsyncQueryable<TEntity>(expression);
        
        public IQueryable<TElement> CreateQuery<TElement>(Expression expression) => new AsyncQueryable<TElement>(expression);
        
        public object? Execute(Expression expression) => _asyncQueryableExtensions.Execute(expression);
        
        public TResult Execute<TResult>(Expression expression) => _asyncQueryableExtensions.Execute<TResult>(expression);
        
        public IAsyncEnumerable<TResult> ExecuteAsync<TResult>(Expression expression) => new AsyncQueryable<TResult>(expression);
        
        TResult IAsyncQueryProvider.ExecuteAsync<TResult>(Expression expression, CancellationToken cancellationToken) => Execute<TResult>(expression);
    }
}