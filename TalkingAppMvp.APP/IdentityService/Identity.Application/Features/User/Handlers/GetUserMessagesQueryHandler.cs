using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.APP.Identity.Application.Features.User.Queries_Commands;
using TalkingAppMvp.APP.Identity.Application.DTOs;
using TalkingAppMvp.APP.Identity.Application.Services;

namespace TalkingAppMvp.APP.Identity.Application.Features.User.Handlers;

public class GetUserMessagesQueryHandler : BaseHandler<GetUserMessagesQuery, List<MessageDto>, GetUserMessagesQueryHandler>
{
    private readonly IUserService _userService;

    public GetUserMessagesQueryHandler(
        IServiceContext context,
        IUserService userService)
        : base(context)
    {
        _userService = userService;
    }

    public override async Task<List<MessageDto>> Handle(GetUserMessagesQuery request, CancellationToken ct)
    {
        var messages = await _userService.GetUserMessagesAsync(request.UserId, ct);
        
        return messages;
    }
}