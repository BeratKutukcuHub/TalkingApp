using MediatR;
using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Message.Application.Interfaces;
using TalkingAppMvp.APP.Message.Application.Features.Room.Queries_Commands;
using TalkingAppMvp.APP.Message.Application.Features.Room.Responses;

namespace TalkingAppMvp.APP.Message.Application.Features.Room.Handlers;

public class InviteUserToRoomCommandHandler : BaseHandler<InviteUserToRoomCommand, InviteUserToRoomResponse, InviteUserToRoomCommandHandler>
{
    private readonly IRoomInviteService _roomInviteService;
    private readonly IUserQueryService _userQueryService;

    public InviteUserToRoomCommandHandler(
        IServiceContext context,
        IRoomInviteService roomInviteService,
        IUserQueryService userQueryService)
        : base(context)
    {
        _roomInviteService = roomInviteService;
        _userQueryService = userQueryService;
    }

    public override async Task<InviteUserToRoomResponse> Handle(InviteUserToRoomCommand request, CancellationToken cancellationToken)
    {
        var user = await _userQueryService.GetByUsernameAsync(request.Username, cancellationToken);
        
        if (user == null)
        {
            throw new InvalidOperationException($"User with username '{request.Username}' not found");
        }

        var invite = await _roomInviteService.CreateInviteAsync(
            request.RoomId,
            Context.CurrentUser.Id,
            user.Id,
            cancellationToken
        );

        return new InviteUserToRoomResponse(
            invite.Id,
            invite.RoomId,
            invite.InvitedUserId,
            invite.InvitedAt
        );
    }
}
