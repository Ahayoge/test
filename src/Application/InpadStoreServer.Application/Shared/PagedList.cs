using Microsoft.EntityFrameworkCore;

namespace InpadStoreServer.Application.Shared;

public class PagedList<T>(List<T> items, int page, int pageSize)
{
    public List<T> Items { get; } = items;

    public int Page { get; private set; } = page;

    public int PageSize { get; private set; } = pageSize;

    public static async Task<PagedList<T>> CreatAsync(IQueryable<T> query, int page, int pageSize)
    {
        var items = await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PagedList<T>(items, page, pageSize);
    }
}