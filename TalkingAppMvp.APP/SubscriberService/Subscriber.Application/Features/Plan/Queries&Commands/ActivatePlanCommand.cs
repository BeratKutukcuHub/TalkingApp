using MediatR;
using TalkingAppMvp.APP.Subscriber.Application.Features.Plan.Responses;

namespace TalkingAppMvp.APP.Subscriber.Application.Features.Plan.Queries_Commands;

public record ActivatePlanCommand(Guid PlanId) : IRequest<ActivatePlanResponse>;





