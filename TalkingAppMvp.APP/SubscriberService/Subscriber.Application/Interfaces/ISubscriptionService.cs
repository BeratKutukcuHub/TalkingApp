using TalkingAppMvp.APP.Subscriber.Domain.Entities;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Enums;

namespace TalkingAppMvp.APP.Subscriber.Application.Interfaces;

public interface ISubscriptionService : IGenericService<Subscription>
{
    Task<Subscription?> GetUserSubscriptionAsync(Guid userId, CancellationToken cancellationToken);
    Task<Subscription> UpgradeSubscriptionAsync(Guid subscriptionId, Guid newPlanId, CancellationToken cancellationToken);
    Task<Subscription> CancelSubscriptionAsync(Guid subscriptionId, CancellationToken cancellationToken);
    Task<Subscription> AttachPlanToUserAsync(Guid userId, Guid planId, CancellationToken cancellationToken);
    Task<(bool Success, int? RemainingLimit, string? ErrorMessage)> UpdateUsageAsync(Guid userId, Guid planId, UsageType usageType, CancellationToken cancellationToken);
    Task<int> ResetAllSubscriptionUsageAsync(CancellationToken cancellationToken = default);
}




