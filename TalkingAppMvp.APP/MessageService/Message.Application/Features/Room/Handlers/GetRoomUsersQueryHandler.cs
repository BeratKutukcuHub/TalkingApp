using AutoMapper;
using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Message.Application.Features.Room.Queries_Commands;
using TalkingAppMvp.APP.Message.Application.Features.Room.Responses;
using TalkingAppMvp.APP.Message.Application.Interfaces;

namespace TalkingAppMvp.APP.Message.Application.Features.Room.Handlers;

public class GetRoomUsersQueryHandler : BaseHandler<GetRoomUsersQuery, GetRoomUsersResponse, GetRoomUsersQueryHandler>
{
    private readonly IRoomMemberService _roomMemberService;
    private readonly IMapper _mapper;

    public GetRoomUsersQueryHandler(
        IServiceContext context,
        IRoomMemberService roomMemberService,
        IMapper mapper)
        : base(context)
    {
        _roomMemberService = roomMemberService;
        _mapper = mapper;
    }

    public override async Task<GetRoomUsersResponse> Handle(GetRoomUsersQuery request, CancellationToken ct)
    {
        var isMember = await _roomMemberService.IsUserMemberOfRoomAsync(Context.CurrentUser.Id, request.RoomId, ct);
        if (!isMember)
        {
            throw new UnauthorizedAccessException("User is not a member of this room");
        }

        var roomUsers = await _roomMemberService.GetRoomUsersWithDetailsAsync(request.RoomId, ct);
        
        var roomUserDtos = roomUsers.Cast<dynamic>().Select(user => new RoomUserDto(
            user.UserId,
            user.Username,
            user.Email,
            user.Role,
            user.JoinedAt,
            user.IsOnline
        )).ToList();
        
        return new GetRoomUsersResponse(roomUserDtos);
    }
}