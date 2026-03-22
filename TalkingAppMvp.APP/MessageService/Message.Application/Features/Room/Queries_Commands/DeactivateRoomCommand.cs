using MediatR;

namespace TalkingAppMvp.APP.Message.Application.Features.Room.Queries_Commands;

public class DeactivateRoomCommand : IRequest<Unit>
{
    public Guid RoomId { get; set; }
}