using MediatR;

namespace TalkingAppMvp.APP.Identity.Application.Features.User.Queries_Commands;

public class GetUserActivityQuery : IRequest<UserActivityDto>
{
    public Guid UserId { get; set; }
}

public record UserActivityDto(
    Guid UserId,
    string Username,
    DateTime LastLoginAt,
    int TotalMessages,
    int TotalRooms,
    bool IsActive,
    bool IsBanned,
    List<RecentActivityDto> RecentActivities
);

public record RecentActivityDto(
    string ActivityType,
    string Description,
    DateTime Timestamp
);