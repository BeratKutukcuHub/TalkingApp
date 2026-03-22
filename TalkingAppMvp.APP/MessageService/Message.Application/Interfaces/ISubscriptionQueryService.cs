namespace TalkingAppMvp.APP.Message.Application.Interfaces;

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
