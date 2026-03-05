using System.Linq.Expressions;
using TalkingAppMvp.App.Shared.Application.Providers;
using TalkingAppMvp.App.Shared.Domain;

namespace TalkingAppMvp.App.Shared.Application.Interfaces
{
    public interface IGenericRepository<T>
    where T : AggregateRoot
    {
        Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken, bool tracking = false);

        Task<List<T>> GetAllAsync(CancellationToken cancellationToken, bool tracking = false);

        Task<T> AddAsync(T entity, CancellationToken cancellationToken);

        Task<T> UpdateAsync(T entity, CancellationToken cancellationToken);

        Task<T> DeleteAsync(Guid id, CancellationToken cancellationToken);

        Task<T> DeleteAsync(T entity, CancellationToken cancellationToken);

        Task<T?> FindOneAsync(Expression<Func<T, bool>> expression, CancellationToken cancellationToken, bool tracking = false);

        Task<List<T>> FindAllAsync(Expression<Func<T, bool>> expression, CancellationToken cancellationToken, bool tracking = false);

        Task<PaginationResult<T>> PaginationToListAsync(Pagination pagination, CancellationToken cancellationToken, bool tracking = false);
    }
}