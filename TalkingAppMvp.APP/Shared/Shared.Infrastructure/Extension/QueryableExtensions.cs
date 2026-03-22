using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using TalkingAppMvp.App.Shared.Application.Providers;

namespace TalkingAppMvp.App.Shared.Infrastructure.Extension;

public static class QueryableExtensions
{
    public static IQueryable<T> WhereIf<T>(
        this IQueryable<T> query,
        bool condition,
        Expression<Func<T, bool>> predicate)
    {
        return condition ? query.Where(predicate) : query;
    }

    public static IQueryable<T> OrderByIf<T, TKey>(
        this IQueryable<T> query,
        bool condition,
        Expression<Func<T, TKey>> keySelector,
        bool descending = false)
    {
        if (!condition) return query;
        return descending ? query.OrderByDescending(keySelector) : query.OrderBy(keySelector);
    }

    public static async Task<PaginationResult<T>> ToPaginatedListAsync<T>(
        this IQueryable<T> query,
        Pagination pagination,
        CancellationToken ct = default)
    {
        var totalCount = await query.CountAsync(ct);
        
        var items = await query
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync(ct);

        return PaginationResult<T>.CreateResponse(items, pagination, totalCount);
    }

    public static async Task<PaginationResult<TResult>> ToPaginatedListAsync<T, TResult>(
        this IQueryable<T> query,
        Pagination pagination,
        Expression<Func<T, TResult>> selector,
        CancellationToken ct = default)
    {
        var totalCount = await query.CountAsync(ct);
        
        var items = await query
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .Select(selector)
            .ToListAsync(ct);

        return PaginationResult<TResult>.CreateResponse(items, pagination, totalCount);
    }
}
