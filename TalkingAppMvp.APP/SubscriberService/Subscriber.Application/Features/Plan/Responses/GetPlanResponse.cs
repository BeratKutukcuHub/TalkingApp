using TalkingAppMvp.APP.Subscriber.Application.Features.Subscription.Responses;

namespace TalkingAppMvp.APP.Subscriber.Application.Features.Plan.Responses;

public record GetPlanResponse(
    Guid Id,
    string Name,
    string Description,
    decimal Price,
    int DurationInDays,
    PlanLimitsDto Limits,
    bool IsActive
);




