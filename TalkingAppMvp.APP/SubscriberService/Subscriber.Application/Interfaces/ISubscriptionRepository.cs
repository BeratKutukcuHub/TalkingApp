using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Subscriber.Domain.Entities;

namespace TalkingAppMvp.APP.Subscriber.Application.Interfaces;

public interface ISubscriptionRepository : IGenericRepository<Subscription>
{
    Task<Subscription?> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken, bool tracking = false);
    Task<Subscription?> GetActiveByUserIdAsync(Guid userId, CancellationToken cancellationToken, bool tracking = false);
    Task<bool> HasActiveSubscriptionAsync(Guid userId, CancellationToken cancellationToken);
    Task<List<Subscription>> GetExpiredSubscriptionsAsync(CancellationToken cancellationToken);
    Task<Subscription?> GetByUserIdWithPlanAsync(Guid userId, CancellationToken cancellationToken, bool tracking = false);
    Task<List<Subscription>> GetAllActiveSubscriptionsAsync(CancellationToken cancellationToken, bool tracking = true);
}




