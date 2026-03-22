using MediatR;
using TalkingAppMvp.App.Shared.Application.Events.Subscriber;
using TalkingAppMvp.App.Shared.Application.Enums;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Subscriber.Application.Interfaces;

namespace TalkingAppMvp.APP.Subscriber.Application.Features.Subscription.Handlers;

public class RoomJoinedEventHandler : INotificationHandler<RoomJoinedEvent>
{
    private readonly ISubscriptionService _subscriptionService;
    private readonly ILogSerilog<RoomJoinedEventHandler> _logger;

    public RoomJoinedEventHandler(
        ISubscriptionService subscriptionService,
        ILogSerilog<RoomJoinedEventHandler> logger)
    {
        _subscriptionService = subscriptionService;
        _logger = logger;
    }

    public async Task Handle(RoomJoinedEvent notification, CancellationToken cancellationToken)
    {
        var logSource = new LogSource(nameof(RoomJoinedEventHandler), nameof(Handle));
        try
        {
            await _subscriptionService.UpdateUsageAsync(
                notification.UserId,
                notification.PlanId,
                UsageType.RoomJoined,
                cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.Error("Failed to update subscription on room join", ex, logSource);
        }
    }
}