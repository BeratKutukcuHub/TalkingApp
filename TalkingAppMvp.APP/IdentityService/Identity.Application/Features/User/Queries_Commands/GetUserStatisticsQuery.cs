using MediatR;

namespace TalkingAppMvp.APP.Identity.Application.Features.User.Queries_Commands;

public class GetUserStatisticsQuery : IRequest<UserStatisticsDto>
{
}

public record UserStatisticsDto(
    int TotalUsers,
    int ActiveUsers,
    int BannedUsers,
    int NewUsersToday,
    Dictionary<string, int> UsersByRole,
    Dictionary<string, int> UserRegistrationsByMonth
);