using MediatR;
using TalkingAppMvp.App.Shared.Application.Enums;
using TalkingAppMvp.APP.Subscriber.Application.Features.Subscription.Responses;

namespace TalkingAppMvp.APP.Subscriber.Application.Features.Subscription.Queries_Commands;

public record UpdateSubscriberUsageCommand(
    Guid UserId,
    Guid PlanId,
    UsageType UsageType
) : IRequest<UpdateSubscriberUsageResponse>;
