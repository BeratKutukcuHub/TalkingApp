using TalkingAppMvp.APP.Message.Application.Features.RoomInvite.Queries_Commands;
using TalkingAppMvp.APP.Message.Application.Features.RoomInvite.Responses;
using TalkingAppMvp.APP.Message.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Domain.Exceptions;

namespace TalkingAppMvp.APP.Message.Application.Features.RoomInvite.Handlers;

public class RejectInviteCommandHandler : BaseHandler<RejectInviteCommand, RejectInviteResponse, RejectInviteCommandHandler>
{
    private readonly IRoomInviteRepository _roomInviteRepository;

    public RejectInviteCommandHandler(
        IServiceContext context,
        IRoomInviteRepository roomInviteRepository)
        : base(context)
    {
        _roomInviteRepository = roomInviteRepository;
    }

    public override async Task<RejectInviteResponse> Handle(RejectInviteCommand request, CancellationToken cancellationToken)
    {
        var invite = await _roomInviteRepository.GetByIdAsync(request.InviteId, cancellationToken);
        
        if (invite == null)
        {
            throw new ValidationException(
                new Dictionary<string, string> { { "InviteId", "Invite not found" } },
                nameof(RejectInviteCommandHandler),
                nameof(Handle)
            );
        }

        if (invite.InvitedUserId != request.UserId)
        {
            throw new ValidationException(
                new Dictionary<string, string> { { "UserId", "User not authorized to reject this invite" } },
                nameof(RejectInviteCommandHandler),
                nameof(Handle)
            );
        }

        invite.Reject();
        
        await _roomInviteRepository.UpdateAsync(invite, cancellationToken);
        await Context.UnitOfWork.SaveChangesAsync(cancellationToken);

        return new RejectInviteResponse(
            request.InviteId,
            true,
            "Invite rejected successfully"
        );
    }
}