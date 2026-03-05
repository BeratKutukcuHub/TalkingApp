using MediatR;
using TalkingAppMvp.APP.Subscriber.Application.Features.Subscription.Responses;

namespace TalkingAppMvp.APP.Subscriber.Application.Features.Subscription.Queries_Commands;

public record GetUserSubscriptionQuery(Guid UserId) : IRequest<GetUserSubscriptionResponse?>;





