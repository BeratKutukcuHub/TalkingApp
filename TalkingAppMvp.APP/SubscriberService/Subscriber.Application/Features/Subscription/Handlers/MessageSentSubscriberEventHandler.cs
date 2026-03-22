using MediatR;
using TalkingAppMvp.App.Shared.Application.Events.Subscriber;
using TalkingAppMvp.App.Shared.Application.Enums;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Subscriber.Application.Interfaces;

namespace TalkingAppmvp.APP.Subscriber.Application.Features.Subscription.Handlers;

public class MessageSentSubscriberEventHandler : INotificationHandler<MessageSentSubscriberEvent>
{
    private readonly ISubscriptionService _subscriptionService;
    private readonly ILogSerilog<MessageSentSubscriberEventHandler> _logger;

    public MessageSentSubscriberEventHandler(
        ISubscriptionService subscriptionService,
        ILogSerilog<MessageSentSubscriberEventHandler> logger)
    {
        _subscriptionService = subscriptionService;
        _logger = logger;
    }

    public async Task Handle(MessageSentSubscriberEvent notification, CancellationToken cancellationToken)
    {
        var logSource = new LogSource(nameof(MessageSentSubscriberEventHandler), nameof(Handle));
        try
        {
            await _subscriptionService.UpdateUsageAsync(
                notification.UserId,
                notification.PlanId,
                UsageType.MessageSent,
                cancellationToken);
        }
        catch (Exception ex)
        {
            _logger.Error("Failed to update subscription on message sent", ex, logSource);
        }
    }
}