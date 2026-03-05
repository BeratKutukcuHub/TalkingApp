namespace TalkingAppMvp.APP.Subscriber.Application.Features.Subscription.Responses;

public record UpgradeSubscriptionResponse(Guid SubscriptionId, Guid NewPlanId, DateTime? NewEndDate);




