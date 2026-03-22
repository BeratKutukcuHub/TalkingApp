using Microsoft.EntityFrameworkCore;
using TalkingAppMvp.App.Shared.Infrastructure.Repositories;
using TalkingAppMvp.APP.Subscriber.Application.Interfaces;
using TalkingAppMvp.APP.Subscriber.Domain.Entities;
using TalkingAppMvp.APP.ContextService.Persistence;

namespace TalkingAppMvp.APP.Subscriber.Infrastructure.Repositories;

public class SubscriptionRepository : GenericRepository<Subscription, BaseDatabaseContext>, ISubscriptionRepository
{
    public SubscriptionRepository(BaseDatabaseContext context) : base(context)
    {
    }

    public new async Task<Subscription?> GetByIdAsync(Guid id, CancellationToken cancellationToken, bool tracking = false)
    {
        var query = Database.Set<Plan>()
            .SelectMany(p => p.Subscriptions)
            .Where(s => s.Id == id && !s.IsDeleted);

        if (!tracking)
            query = query.AsNoTracking();

        return await query.FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Subscription?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken, bool tracking = false)
    {
        var query = Database.Set<Plan>()
            .SelectMany(p => p.Subscriptions)
            .Where(s => s.UserId == userId && !s.IsDeleted);

        if (!tracking)
            query = query.AsNoTracking();

        return await query.FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<Subscription?> GetActiveByUserIdAsync(Guid userId, CancellationToken cancellationToken, bool tracking = false)
    {
        var query = Database.Set<Plan>()
            .Include(p => p.Subscriptions)
            .SelectMany(p => p.Subscriptions)
            .Where(s => s.UserId == userId && s.IsActive && !s.IsDeleted);

        if (!tracking)
            query = query.AsNoTracking();

        return await query.FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> HasActiveSubscriptionAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await Database.Set<Plan>()
            .SelectMany(p => p.Subscriptions)
            .AnyAsync(s => s.UserId == userId && s.IsActive && !s.IsDeleted, cancellationToken);
    }

    public async Task<List<Subscription>> GetExpiredSubscriptionsAsync(CancellationToken cancellationToken)
    {
        var now = DateTime.UtcNow;
        return await Database.Set<Plan>()
            .SelectMany(p => p.Subscriptions)
            .Where(s => s.IsActive && s.EndDate.HasValue && s.EndDate.Value <= now && !s.IsDeleted)
            .ToListAsync(cancellationToken);
    }

    public async Task<Subscription?> GetByUserIdWithPlanAsync(Guid userId, CancellationToken cancellationToken, bool tracking = false)
    {
        var query = Database.Set<Subscription>()
            .Include(s => s.Plan)
            .Where(s => s.UserId == userId && !s.IsDeleted);

        if (!tracking)
            query = query.AsNoTracking();

        return await query.FirstOrDefaultAsync(cancellationToken);
    }

    public new async Task<Subscription> AddAsync(Subscription subscription, CancellationToken cancellationToken)
    {
        var plan = await Database.Set<Plan>()
            .Include(p => p.Subscriptions)
            .FirstOrDefaultAsync(p => p.Id == subscription.PlanId, cancellationToken);

        if (plan == null)
            throw new InvalidOperationException($"Plan with ID '{subscription.PlanId}' not found");

        plan.Subscriptions.Add(subscription);
        await Database.SaveChangesAsync(cancellationToken);

        return subscription;
    }

    public new async Task<Subscription> UpdateAsync(Subscription subscription, CancellationToken cancellationToken)
    {
        var plan = await Database.Set<Plan>()
            .Include(p => p.Subscriptions)
            .FirstOrDefaultAsync(p => p.Subscriptions.Any(s => s.Id == subscription.Id), cancellationToken);

        if (plan == null)
            throw new InvalidOperationException($"Subscription with ID '{subscription.Id}' not found");

        await Database.SaveChangesAsync(cancellationToken);

        return subscription;
    }

    public async Task<List<Subscription>> GetAllActiveSubscriptionsAsync(CancellationToken cancellationToken, bool tracking = true)
    {
        var query = Database.Set<Subscription>()
            .Where(s => s.IsActive && !s.IsDeleted);

        if (!tracking)
            query = query.AsNoTracking();

        return await query.ToListAsync(cancellationToken);
    }
}
