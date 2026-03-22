using TalkingAppMvp.APP.Subscriber.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Interfaces;

namespace TalkingAppMvp.APP.Subscriber.Application.Services;

public class SubscriptionQueryService : ISubscriptionQueryService
{
    private readonly ISubscriptionRepository _subscriptionRepository;
    private readonly ILogSerilog<SubscriptionQueryService> _logger;

    public SubscriptionQueryService(
        ISubscriptionRepository subscriptionRepository,
        ILogSerilog<SubscriptionQueryService> logger)
    {
        _subscriptionRepository = subscriptionRepository;
        _logger = logger;
    }

    public async Task<UserSubscriptionUsageDto?> GetUserSubscriptionUsageAsync(Guid userId, CancellationToken ct)
    {
        var logSource = new LogSource(nameof(SubscriptionQueryService), nameof(GetUserSubscriptionUsageAsync));
        
        var subscription = await _subscriptionRepository.GetByUserIdWithPlanAsync(userId, ct);
        
        if (subscription == null)
        {
            _logger.Warning($"Subscription not found for user {userId}", logSource);
            return null;
        }

        var limits = subscription.Plan?.Limits;

        return new UserSubscriptionUsageDto(
            subscription.CurrentMessageUsage,
            limits?.MaxDailyMessages ?? 0,
            subscription.CurrentRoomCreatedUsage,
            limits?.MaxRooms ?? 0,
            subscription.CurrentJoinToRoomUsage,
            limits?.MaxRoomParticipants ?? 0,
            subscription.CurrentAIUsage,
            limits?.MaxAIMessages ?? 0
        );
    }
}
