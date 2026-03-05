using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Subscriber.Application.Features.Subscription.Queries_Commands;
using TalkingAppMvp.APP.Subscriber.Application.Features.Subscription.Responses;
using TalkingAppMvp.APP.Subscriber.Application.Interfaces;

namespace TalkingAppMvp.APP.Subscriber.Application.Features.Subscription.Handlers;

public class UpdateSubscriberUsageCommandHandler : BaseHandler<UpdateSubscriberUsageCommand, UpdateSubscriberUsageResponse, UpdateSubscriberUsageCommandHandler>
{
    private readonly ISubscriptionService _subscriptionService;

    public UpdateSubscriberUsageCommandHandler(
        ISubscriptionService subscriptionService,
        IHandlerContext context)
        : base(context)
    {
        _subscriptionService = subscriptionService;
    }

    public override async Task<UpdateSubscriberUsageResponse> Handle(UpdateSubscriberUsageCommand request, CancellationToken cancellationToken)
    {
        var (success, remainingLimit, errorMessage) = await _subscriptionService.UpdateUsageAsync(
            request.UserId,
            request.PlanId,
            request.UsageType,
            cancellationToken);

        return new UpdateSubscriberUsageResponse(success, remainingLimit, errorMessage);
    }
}
