using MediatR;
using TalkingAppMvp.APP.Message.Application.Features.MessageSettings.Responses;

namespace TalkingAppMvp.APP.Message.Application.Features.MessageSettings.Queries_Commands;

public record UpdateInviteSettingsCommand(
    Guid UserId,
    bool RequireApproval
) : IRequest<InviteSettingsResponse>;
