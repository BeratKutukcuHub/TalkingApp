using MediatR;
using TalkingAppMvp.APP.Message.Application.Features.Room.Responses;

namespace TalkingAppMvp.APP.Message.Application.Features.Room.Queries_Commands;

public record GetRoomMessagesQuery(Guid RoomId, int Page = 1, int PageSize = 50) : IRequest<GetRoomMessagesResponse>;