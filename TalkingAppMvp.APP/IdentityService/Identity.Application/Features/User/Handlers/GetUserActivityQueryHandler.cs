using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.APP.Identity.Application.Features.User.Queries_Commands;
using TalkingAppMvp.APP.Identity.Application.Services;

namespace TalkingAppMvp.APP.Identity.Application.Features.User.Handlers;

public class GetUserActivityQueryHandler : BaseHandler<GetUserActivityQuery, UserActivityDto, GetUserActivityQueryHandler>
{
    private readonly IUserService _userService;

    public GetUserActivityQueryHandler(
        IServiceContext context,
        IUserService userService)
        : base(context)
    {
        _userService = userService;
    }

    public override async Task<UserActivityDto> Handle(GetUserActivityQuery request, CancellationToken ct)
    {
        var activity = await _userService.GetUserActivityAsync(request.UserId, ct);
        
        return new UserActivityDto(
            activity.UserId,
            activity.Username,
            activity.LastLoginAt,
            activity.TotalMessages,
            activity.TotalRooms,
            activity.IsActive,
            activity.IsBanned,
            activity.RecentActivities.Select(a => new RecentActivityDto(
                a.ActivityType,
                a.Description,
                a.Timestamp
            )).ToList()
        );
    }
}