using TalkingAppMvp.App.Shared.Application.Providers;

namespace TalkingAppMvp.App.Shared.Infrastructure.Extension
{
    public static class EFCoreExtensions
    {
        public static IQueryable<T> PaginationListAsync<T>(this IQueryable<T> queryable, Pagination pagination)
        {
            queryable.Skip((pagination.PageNumber - 1) * pagination.PageSize).Take(pagination.PageSize);
            return queryable;
        }
    }
}