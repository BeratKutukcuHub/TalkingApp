using MediatR;
using TalkingAppMvp.APP.Subscriber.Application.Features.Plan.Responses;

namespace TalkingAppMvp.APP.Subscriber.Application.Features.Plan.Queries_Commands;

public record UpdatePlanCommand(
    Guid PlanId,
    string Name,
    string Description,
    decimal Price,
    int DurationInDays,
    int MaxRooms,
    int MaxRoomParticipants,
    int MaxDailyMessages,
    bool CanApplyRoomRestrictions,
    bool CanCustomizeRoomAppearance,
    bool CanToggleRoomVisibility
) : IRequest<UpdatePlanResponse>;





