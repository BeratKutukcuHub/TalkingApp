using MediatR;
using TalkingAppMvp.APP.Message.Application.Features.RoomInvite.Responses;

namespace TalkingAppMvp.APP.Message.Application.Features.RoomInvite.Queries_Commands;

public record AcceptInviteCommand(Guid InviteId, Guid UserId) : IRequest<AcceptInviteResponse>;
