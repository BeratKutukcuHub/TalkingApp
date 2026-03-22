using TalkingAppMvp.APP.Message.Application.Features.RoomInvite.Queries_Commands;
using TalkingAppMvp.APP.Message.Application.Features.RoomInvite.Responses;
using TalkingAppMvp.APP.Message.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.App.Shared.Application.Interfaces;

namespace TalkingAppMvp.APP.Message.Application.Features.RoomInvite.Handlers;

public class GetInvitesByUserIdQueryHandler : BaseHandler<GetInvitesByUserIdQuery, GetInvitesByUserIdResponse, GetInvitesByUserIdQueryHandler>
{
    private readonly IRoomInviteRepository _roomInviteRepository;
    private readonly IRoomRepository _roomRepository;
    private readonly IUserQueryService _userQueryService;

    public GetInvitesByUserIdQueryHandler(
        IServiceContext context,
        IRoomInviteRepository roomInviteRepository,
        IRoomRepository roomRepository,
        IUserQueryService userQueryService)
        : base(context)
    {
        _roomInviteRepository = roomInviteRepository;
        _roomRepository = roomRepository;
        _userQueryService = userQueryService;
    }

    public override async Task<GetInvitesByUserIdResponse> Handle(GetInvitesByUserIdQuery request, CancellationToken cancellationToken)
    {
        var invites = await _roomInviteRepository.GetUserInvitesAsync(request.UserId, request.Status, cancellationToken);
        
        var inviteDtos = new List<UserInviteDto>();
        
        foreach (var invite in invites)
        {
            var room = await _roomRepository.GetByIdAsync(invite.RoomId, cancellationToken);
            var inviter = await _userQueryService.GetByIdAsync(invite.InviterId, cancellationToken);
            
            if (room != null && inviter != null)
            {
                inviteDtos.Add(new UserInviteDto(
                    invite.Id,
                    invite.RoomId,
                    room.Name,
                    invite.InviterId,
                    inviter.Username,
                    invite.Status,
                    invite.InvitedAt,
                    invite.RespondedAt
                ));
            }
        }
        
        return new GetInvitesByUserIdResponse(inviteDtos);
    }
}