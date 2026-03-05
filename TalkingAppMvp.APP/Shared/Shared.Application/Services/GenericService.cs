using System.Linq.Expressions;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Providers;
using TalkingAppMvp.App.Shared.Domain;

namespace TalkingAppMvp.App.Shared.Application.Services;

public class GenericService<T> : IGenericService<T> where T : AggregateRoot
{
    protected readonly IGenericRepository<T> Repository;
    protected readonly IServiceContext Context;
    protected readonly ILogSerilog<T> Logger;

    public GenericService(
        IGenericRepository<T> repository,
        IServiceContext context,
        ILogSerilog<T> logger)
    {
        Repository = repository;
        Context = context;
        Logger = logger;
    }

    public virtual async Task<T?> GetByIdAsync(Guid id, CancellationToken cancellationToken, bool tracking = false)
    {
        Logger.Information("Getting {EntityName} by id: {Id}", new LogSource(nameof(GenericService<T>), nameof(GetByIdAsync)), typeof(T).Name, id);
        return await Repository.GetByIdAsync(id, cancellationToken, tracking);
    }

    public virtual async Task<List<T>> GetAllAsync(CancellationToken cancellationToken, bool tracking = false)
    {
        Logger.Information("Getting all {EntityName}", new LogSource(nameof(GenericService<T>), nameof(GetAllAsync)), typeof(T).Name);
        return await Repository.GetAllAsync(cancellationToken, tracking);
    }

    public virtual async Task<T> AddAsync(T entity, CancellationToken cancellationToken)
    {
        Logger.Information("Adding new {EntityName} by user: {UserId}", new LogSource(nameof(GenericService<T>), nameof(AddAsync)), typeof(T).Name, Context.CurrentUser.Id);
        
        var result = await Repository.AddAsync(entity, cancellationToken);
        await Context.UnitOfWork.SaveChangesAsync(cancellationToken);
        
        Logger.Information("{EntityName} created successfully with id: {Id}", new LogSource(nameof(GenericService<T>), nameof(AddAsync)), typeof(T).Name, result.Id);
        return result;
    }

    public virtual async Task<T> UpdateAsync(T entity, CancellationToken cancellationToken)
    {
        Logger.Information("Updating {EntityName} with id: {Id} by user: {UserId}", new LogSource(nameof(GenericService<T>), nameof(UpdateAsync)), typeof(T).Name, entity.Id, Context.CurrentUser.Id);
        
        var result = await Repository.UpdateAsync(entity, cancellationToken);
        await Context.UnitOfWork.SaveChangesAsync(cancellationToken);
        
        Logger.Information("{EntityName} updated successfully with id: {Id}", new LogSource(nameof(GenericService<T>), nameof(UpdateAsync)), typeof(T).Name, result.Id);
        return result;
    }

    public virtual async Task<T> DeleteAsync(Guid id, CancellationToken cancellationToken)
    {
        Logger.Information("Deleting {EntityName} with id: {Id} by user: {UserId}", new LogSource(nameof(GenericService<T>), nameof(DeleteAsync)), typeof(T).Name, id, Context.CurrentUser.Id);
        
        var result = await Repository.DeleteAsync(id, cancellationToken);
        await Context.UnitOfWork.SaveChangesAsync(cancellationToken);
        
        Logger.Information("{EntityName} deleted successfully with id: {Id}", new LogSource(nameof(GenericService<T>), nameof(DeleteAsync)), typeof(T).Name, id);
        return result;
    }

    public virtual async Task<T> DeleteAsync(T entity, CancellationToken cancellationToken)
    {
        Logger.Information("Deleting {EntityName} by user: {UserId}", new LogSource(nameof(GenericService<T>), nameof(DeleteAsync)), typeof(T).Name, Context.CurrentUser.Id);
        
        var result = await Repository.DeleteAsync(entity, cancellationToken);
        await Context.UnitOfWork.SaveChangesAsync(cancellationToken);
        
        Logger.Information("{EntityName} deleted successfully", new LogSource(nameof(GenericService<T>), nameof(DeleteAsync)), typeof(T).Name);
        return result;
    }

    public virtual async Task<T?> FindOneAsync(Expression<Func<T, bool>> expression, CancellationToken cancellationToken, bool tracking = false)
    {
        Logger.Information("Finding one {EntityName} with expression", new LogSource(nameof(GenericService<T>), nameof(FindOneAsync)), typeof(T).Name);
        return await Repository.FindOneAsync(expression, cancellationToken, tracking);
    }

    public virtual async Task<List<T>> FindAllAsync(Expression<Func<T, bool>> expression, CancellationToken cancellationToken, bool tracking = false)
    {
        Logger.Information("Finding all {EntityName} with expression", new LogSource(nameof(GenericService<T>), nameof(FindAllAsync)), typeof(T).Name);
        return await Repository.FindAllAsync(expression, cancellationToken, tracking);
    }

    public virtual async Task<PaginationResult<T>> PaginationToListAsync(Pagination pagination, CancellationToken cancellationToken, bool tracking = false)
    {
        Logger.Information("Getting paginated {EntityName}", new LogSource(nameof(GenericService<T>), nameof(PaginationToListAsync)), typeof(T).Name);
        return await Repository.PaginationToListAsync(pagination, cancellationToken, tracking);
    }
}
