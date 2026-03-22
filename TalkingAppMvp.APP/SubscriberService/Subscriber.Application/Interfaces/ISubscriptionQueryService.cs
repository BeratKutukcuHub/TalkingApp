namespace TalkingAppMvp.APP.Subscriber.Application.Interfaces;

public interface ISubscriptionQueryService
{
    Task<UserSubscriptionUsageDto?> GetUserSubscriptionUsageAsync(Guid userId, CancellationToken ct);
}

public record UserSubscriptionUsageDto(
    int CurrentMessageUsage,
    int MaxMessages,
    int CurrentRoomCreatedUsage,
    int MaxRooms,
    int CurrentJoinToRoomUsage,
    int MaxJoinToRoom,
    int CurrentAIUsage,
    int MaxAIMessages
);

public record PlanLimitsDto(
    int MaxRooms,
    int MaxRoomParticipants,
    int MaxDailyMessages,
    int MaxAIMessages,
    bool CanApplyRoomRestrictions,
    bool CanCustomizeRoomAppearance,
    bool CanToggleRoomVisibility
);

public record UserSubscriptionDto(
    Guid Id,
    Guid UserId,
    Guid PlanId,
    bool IsActive,
    DateTime StartDate,
    DateTime EndDate,
    PlanLimitsDto Limits
);

public record UserSubscriptionWithPlanDto(
    Guid Id,
    Guid UserId,
    Guid PlanId,
    bool IsActive,
    DateTime StartDate,
    DateTime EndDate,
    PlanDto Plan
);
