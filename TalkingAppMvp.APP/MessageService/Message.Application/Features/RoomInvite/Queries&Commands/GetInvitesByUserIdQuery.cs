using MediatR;
using TalkingAppMvp.APP.Message.Application.Features.RoomInvite.Responses;
using TalkingAppMvp.APP.Message.Domain.Enums;
using TalkingAppMvp.App.Shared.Application.Interfaces;

namespace TalkingAppMvp.APP.Message.Application.Features.RoomInvite.Queries_Commands;

public record GetInvitesByUserIdQuery(Guid UserId, InviteStatus? Status = null) : IRequest<GetInvitesByUserIdResponse>;
