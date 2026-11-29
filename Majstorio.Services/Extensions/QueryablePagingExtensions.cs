using Majstorio.Model.Requests;
using Majstorio.Model.Responses;
using Microsoft.EntityFrameworkCore;

namespace Majstorio.Services.Extensions;

public static class QueryablePagingExtensions
{
    public static async Task<PagedResponse<TResult>> ToPagedAsync<TSource, TResult>(
        this IQueryable<TSource> query,
        BaseSearchRequest search,
        Func<List<TSource>, List<TResult>> map)
    {
        var totalCount = await query.CountAsync();
        var items = await query
            .Skip((search.Page - 1) * search.PageSize)
            .Take(search.PageSize)
            .ToListAsync();

        return new PagedResponse<TResult>
        {
            Items = map(items),
            TotalCount = totalCount,
            Page = search.Page,
            PageSize = search.PageSize
        };
    }
}
