using TalkingAppMvp.APP.Message.Application.Features.RoomInvite.Queries_Commands;
using TalkingAppMvp.APP.Message.Application.Features.RoomInvite.Responses;
using TalkingAppMvp.APP.Message.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Domain.Exceptions;

namespace TalkingAppMvp.APP.Message.Application.Features.RoomInvite.Handlers;

public class AcceptInviteCommandHandler : BaseHandler<AcceptInviteCommand, AcceptInviteResponse, AcceptInviteCommandHandler>
{
    private readonly IRoomInviteService _roomInviteService;

    public AcceptInviteCommandHandler(
        IServiceContext context,
        IRoomInviteService roomInviteService)
        : base(context)
    {
        _roomInviteService = roomInviteService;
    }

    public override async Task<AcceptInviteResponse> Handle(AcceptInviteCommand request, CancellationToken cancellationToken)
    {
        try
        {
            var invite = await _roomInviteService.AcceptInviteAsync(request.InviteId, request.UserId, cancellationToken);

            return new AcceptInviteResponse(
                request.InviteId,
                invite.RoomId,
                true,
                "Invite accepted successfully"
            );
        }
        catch (InvalidOperationException ex)
        {
            throw new ValidationException(
                new Dictionary<string, string> { { "InviteId", ex.Message } },
                nameof(AcceptInviteCommandHandler),
                nameof(Handle)
            );
        }
    }
}
