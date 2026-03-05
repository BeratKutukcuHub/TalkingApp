using MediatR;
using TalkingAppMvp.APP.Subscriber.Application.Features.Subscription.Responses;

namespace TalkingAppMvp.APP.Subscriber.Application.Features.Subscription.Queries_Commands;

public record UpgradeSubscriptionCommand(
    Guid SubscriptionId,
    Guid NewPlanId
) : IRequest<UpgradeSubscriptionResponse>;





