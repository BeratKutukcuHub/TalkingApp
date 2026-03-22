using MediatR;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.APP.Message.Application.Features.Room.Queries_Commands;
using TalkingAppMvp.APP.Message.Application.Interfaces;

namespace TalkingAppMvp.APP.Message.Application.Features.Room.Handlers;

public class ActivateRoomCommandHandler : BaseHandler<ActivateRoomCommand, Unit, ActivateRoomCommandHandler>
{
    private readonly IRoomService _roomService;

    public ActivateRoomCommandHandler(
        IServiceContext context,
        IRoomService roomService)
        : base(context)
    {
        _roomService = roomService;
    }

    public override async Task<Unit> Handle(ActivateRoomCommand request, CancellationToken ct)
    {
        await _roomService.ActivateRoomAsync(request.RoomId, ct);
        await Context.UnitOfWork.SaveChangesAsync(ct);
        
        return Unit.Value;
    }
}