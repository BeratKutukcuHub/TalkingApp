using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Message.Application.Features.Room.Queries_Commands;
using TalkingAppMvp.APP.Message.Application.Features.Room.Responses;
using TalkingAppMvp.APP.Message.Application.Interfaces;
using TalkingAppMvp.APP.Message.Domain.Enums;

namespace TalkingAppMvp.APP.Message.Application.Features.Room.Handlers;

public class CreateRoomCommandHandler : BaseHandler<CreateRoomCommand, CreateRoomResponse, CreateRoomCommandHandler>
{
    private readonly IRoomService _roomService;

    public CreateRoomCommandHandler(
        IServiceContext context,
        IRoomService roomService)
        : base(context)
    {
        _roomService = roomService;
    }

    public override async Task<CreateRoomResponse> Handle(CreateRoomCommand request, CancellationToken cancellationToken)
    {
        var room = await _roomService.CreateRoomAsync(
            request.Name,
            RoomType.Group,
            Context.CurrentUser.Id,
            request.Avatar,
            cancellationToken
        );

        return new CreateRoomResponse(
            room.Id,
            room.Name,
            room.Avatar,
            room.CreatedAt
        );
    }
}
