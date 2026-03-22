using MessageInterfaces = TalkingAppMvp.APP.Message.Application.Interfaces;
using SubscriberInterfaces = TalkingAppMvp.APP.Subscriber.Application.Interfaces;

namespace TalkingAppMvp.APP.TalkingApp.API.Concretes;

public class MessageServiceSubscriptionAdapter : MessageInterfaces.ISubscriptionQueryService
{
    private readonly SubscriberInterfaces.ISubscriptionQueryService _subscriberService;

    public MessageServiceSubscriptionAdapter(
        SubscriberInterfaces.ISubscriptionQueryService subscriberService)
    {
        _subscriberService = subscriberService;
    }

    public async Task<MessageInterfaces.UserSubscriptionUsageDto?> GetUserSubscriptionUsageAsync(
        Guid userId, CancellationToken ct)
    {
        var subscription = await _subscriberService.GetUserSubscriptionUsageAsync(userId, ct);
        if (subscription == null) return null;

        return new MessageInterfaces.UserSubscriptionUsageDto(
            subscription.CurrentMessageUsage,
            subscription.MaxMessages,
            subscription.CurrentRoomCreatedUsage,
            subscription.MaxRooms,
            subscription.CurrentJoinToRoomUsage,
            subscription.MaxJoinToRoom,
            subscription.CurrentAIUsage,
            subscription.MaxAIMessages
        );
    }
}
