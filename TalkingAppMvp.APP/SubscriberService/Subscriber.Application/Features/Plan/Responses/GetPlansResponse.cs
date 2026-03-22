namespace TalkingAppMvp.APP.Subscriber.Application.Features.Plan.Responses;

public record GetPlansResponse(
    List<PlanResponse> Plans
);

public record PlanResponse(
    Guid Id,
    string Name,
    string Description,
    decimal Price,
    int DurationInDays,
    PlanLimitsResponse Limits,
    bool IsActive
);

public record PlanLimitsResponse(
    int MaxRooms,
    int MaxRoomParticipants,
    int MaxDailyMessages,
    int MaxAIMessages,
    bool CanApplyRoomRestrictions,
    bool CanCustomizeRoomAppearance,
    bool CanToggleRoomVisibility
);