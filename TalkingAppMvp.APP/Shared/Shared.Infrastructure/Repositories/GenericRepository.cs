using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Providers;
using TalkingAppMvp.App.Shared.Domain;
using TalkingAppMvp.App.Shared.Infrastructure.Extension;

namespace TalkingAppMvp.App.Shared.Infrastructure.Repositories;

public abstract class GenericRepository<T, TContext> : IGenericRepository<T>
    where T : AggregateRoot
    where TContext : DbContext
{
    protected readonly TContext Database;
    
    public GenericRepository(TContext context)
    {
        Database = context;
    }

    public virtual async Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken, bool tracking = false) =>
        tracking ? await Database.Set<T>().FirstOrDefaultAsync(e => e.Id == id, cancellationToken) : 
        await Database.Set<T>().AsNoTracking().FirstOrDefaultAsync(e => e.Id == id, cancellationToken);

    public virtual async Task<List<T>> GetAllAsync(CancellationToken cancellationToken, bool tracking = false) =>
        tracking ? await Database.Set<T>().ToListAsync(cancellationToken) :
        await Database.Set<T>().AsNoTracking().ToListAsync(cancellationToken);

    public virtual async Task<T> AddAsync(T entity, CancellationToken cancellationToken)
    {
        await Database.Set<T>().AddAsync(entity, cancellationToken);
        return entity;
    }

    public virtual async Task<T> UpdateAsync(T entity, CancellationToken cancellationToken)
    {
        Database.Set<T>().Update(entity);
        return entity;
    }

    public virtual async Task<T> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        var entity = await GetByIdAsync(id, cancellationToken, tracking: true);
        if (entity == null)
            throw new InvalidOperationException($"Entity with id {id} not found");
        return await DeleteAsync(entity, cancellationToken);
    }
    
    public virtual async Task<T> DeleteAsync(T entity, CancellationToken cancellationToken)
    {
        Database.Set<T>().Remove(entity);
        return entity;
    }

    public virtual async Task<T?> FindOneAsync(Expression<Func<T, bool>> expression, CancellationToken cancellationToken,
        bool tracking = false)
    {
        return tracking ? await Database.Set<T>().FirstOrDefaultAsync(expression, cancellationToken) :
            await Database.Set<T>().AsNoTracking().FirstOrDefaultAsync(expression, cancellationToken);
    }

    public virtual async Task<List<T>> FindAllAsync(Expression<Func<T, bool>> expression, CancellationToken cancellationToken,
        bool tracking = false)
    {
        return tracking ? await Database.Set<T>().Where(expression).ToListAsync(cancellationToken) :
            await Database.Set<T>().AsNoTracking().Where(expression).ToListAsync(cancellationToken);
    }

    public virtual async Task<PaginationResult<T>> PaginationToListAsync(
        Pagination pagination,
        CancellationToken cancellationToken,
        bool tracking = false)
    {
        List<T> datas;
        IQueryable<T> result = Database.Set<T>().PaginationListAsync<T>(pagination);
        var count = await Database.Set<T>().CountAsync(cancellationToken);

        if (tracking)
        {
            datas = await result.AsTracking().ToListAsync(cancellationToken);
        }
        else 
        {
            datas = await result.AsNoTracking().ToListAsync(cancellationToken);
        }

        return PaginationResult<T>.CreateResponse(datas, pagination, count);
    }
}
