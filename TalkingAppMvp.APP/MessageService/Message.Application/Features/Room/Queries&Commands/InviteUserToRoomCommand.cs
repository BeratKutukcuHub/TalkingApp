using MediatR;
using TalkingAppMvp.APP.Message.Application.Features.Room.Responses;

namespace TalkingAppMvp.APP.Message.Application.Features.Room.Queries_Commands;

public record InviteUserToRoomCommand(
    Guid RoomId,
    string Username
) : IRequest<InviteUserToRoomResponse>;
