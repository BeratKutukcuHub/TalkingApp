using Microsoft.EntityFrameworkCore;
using TalkingAppMvp.App.Shared.Infrastructure.Repositories;
using TalkingAppMvp.APP.Subscriber.Application.Interfaces;
using TalkingAppMvp.APP.Subscriber.Domain.Entities;
using TalkingAppMvp.APP.Subscriber.Infrastructure.Persistence;

namespace TalkingAppMvp.APP.Subscriber.Infrastructure.Repositories;

public class PlanRepository : GenericRepository<Plan, SubscriberDbContext>, IPlanRepository
{
    public PlanRepository(SubscriberDbContext context) : base(context)
    {
    }

    public async Task<Plan?> GetByNameAsync(string name, CancellationToken cancellationToken, bool tracking = false)
    {
        var query = Database.Set<Plan>().Where(p => p.Name == name && !p.IsDeleted);

        if (!tracking)
            query = query.AsNoTracking();

        return await query.FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<bool> ExistsByNameAsync(string name, CancellationToken cancellationToken)
    {
        return await Database.Set<Plan>()
            .AnyAsync(p => p.Name == name && !p.IsDeleted, cancellationToken);
    }

    public async Task<List<Plan>> GetAllActiveAsync(CancellationToken cancellationToken)
    {
        return await Database.Set<Plan>()
            .Where(p => p.IsActive && !p.IsDeleted)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }
}
