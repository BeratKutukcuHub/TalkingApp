namespace TalkingAppMvp.APP.Subscriber.Application.Features.Subscription.Responses;

public record GetUserSubscriptionResponse(
    Guid SubscriptionId,
    Guid UserId,
    Guid PlanId,
    string PlanName,
    DateTime StartDate,
    DateTime? EndDate,
    bool IsActive,
    bool AutoRenew,
    PlanLimitsDto Limits
);

public record PlanLimitsDto(
    int MaxRooms,
    int MaxRoomParticipants,
    int MaxDailyMessages,
    bool CanApplyRoomRestrictions,
    bool CanCustomizeRoomAppearance,
    bool CanToggleRoomVisibility
);




