using MediatR;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.APP.Message.Application.Features.Room.Queries_Commands;
using TalkingAppMvp.APP.Message.Application.Interfaces;

namespace TalkingAppMvp.APP.Message.Application.Features.Room.Handlers;

public class RemoveUserFromRoomCommandHandler : BaseHandler<RemoveUserFromRoomCommand, Unit, RemoveUserFromRoomCommandHandler>
{
    private readonly IRoomMemberService _roomMemberService;

    public RemoveUserFromRoomCommandHandler(
        IServiceContext context,
        IRoomMemberService roomMemberService)
        : base(context)
    {
        _roomMemberService = roomMemberService;
    }

    public override async Task<Unit> Handle(RemoveUserFromRoomCommand request, CancellationToken ct)
    {
        await _roomMemberService.RemoveUserFromRoomAsync(request.RoomId, request.UserId, ct);
        await Context.UnitOfWork.SaveChangesAsync(ct);
        
        return Unit.Value;
    }
}