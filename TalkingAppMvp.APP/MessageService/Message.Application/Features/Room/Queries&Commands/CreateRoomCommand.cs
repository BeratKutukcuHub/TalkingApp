using MediatR;
using TalkingAppMvp.APP.Message.Application.Features.Room.Responses;

namespace TalkingAppMvp.APP.Message.Application.Features.Room.Queries_Commands;

public record CreateRoomCommand(
    string Name,
    string? Avatar
) : IRequest<CreateRoomResponse>;
