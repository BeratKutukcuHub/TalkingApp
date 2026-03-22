using MediatR;
using TalkingAppMvp.APP.Message.Application.DTOs;

namespace TalkingAppMvp.APP.Message.Application.Features.Message.Queries_Commands;

public record GetRoomMessagesBySequenceQuery(
    Guid RoomId,
    int FromSequence,
    int ToSequence
) : IRequest<RoomMessagesResponse>;