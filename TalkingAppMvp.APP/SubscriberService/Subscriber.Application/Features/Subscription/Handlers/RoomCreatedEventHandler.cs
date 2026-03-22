using MediatR;
using TalkingAppMvp.App.Shared.Application.Events.Subscriber;
using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Enums;
using TalkingAppMvp.APP.Subscriber.Application.Interfaces;

namespace TalkingAppMvp.APP.Subscriber.Application.Features.Subscription.Handlers;

public class RoomCreatedEventHandler : INotificationHandler<RoomCreatedEvent>
{
    private readonly ISubscriptionService _subscriptionService;
    private readonly ILogSerilog<RoomCreatedEventHandler> _logger;

    public RoomCreatedEventHandler(
        ISubscriptionService subscriptionService,
        ILogSerilog<RoomCreatedEventHandler> logger)
    {
        _subscriptionService = subscriptionService;
        _logger = logger;
    }

    public async Task Handle(RoomCreatedEvent notification, CancellationToken cancellationToken)
    {
        var logSource = new LogSource(nameof(RoomCreatedEventHandler), nameof(Handle));
        try
        {
            await _subscriptionService.UpdateUsageAsync(
                notification.UserId,
                notification.PlanId,
                UsageType.RoomCreated,
                cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.Error("Failed to update subscription on room creation", ex, logSource);
        }
    }
}