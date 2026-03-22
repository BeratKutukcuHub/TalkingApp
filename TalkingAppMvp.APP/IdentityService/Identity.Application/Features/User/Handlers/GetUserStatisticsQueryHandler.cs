using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.APP.Identity.Application.Features.User.Queries_Commands;
using TalkingAppMvp.APP.Identity.Application.Services;

namespace TalkingAppMvp.APP.Identity.Application.Features.User.Handlers;

public class GetUserStatisticsQueryHandler : BaseHandler<GetUserStatisticsQuery, UserStatisticsDto, GetUserStatisticsQueryHandler>
{
    private readonly IUserService _userService;

    public GetUserStatisticsQueryHandler(
        IServiceContext context,
        IUserService userService)
        : base(context)
    {
        _userService = userService;
    }

    public override async Task<UserStatisticsDto> Handle(GetUserStatisticsQuery request, CancellationToken ct)
    {
        var statistics = await _userService.GetUserStatisticsAsync(ct);
        
        return new UserStatisticsDto(
            statistics.TotalUsers,
            statistics.ActiveUsers,
            statistics.BannedUsers,
            statistics.NewUsersToday,
            statistics.UsersByRole,
            statistics.UserRegistrationsByMonth
        );
    }
}