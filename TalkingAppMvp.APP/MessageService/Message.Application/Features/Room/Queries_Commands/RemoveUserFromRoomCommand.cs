using MediatR;

namespace TalkingAppMvp.APP.Message.Application.Features.Room.Queries_Commands;

public class RemoveUserFromRoomCommand : IRequest<Unit>
{
    public Guid RoomId { get; set; }
    public Guid UserId { get; set; }
}