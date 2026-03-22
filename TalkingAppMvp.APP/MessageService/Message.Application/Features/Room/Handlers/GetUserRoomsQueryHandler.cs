using AutoMapper;
using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Message.Application.Features.Room.Queries_Commands;
using TalkingAppMvp.APP.Message.Application.Features.Room.Responses;
using TalkingAppMvp.APP.Message.Application.Interfaces;

namespace TalkingAppMvp.APP.Message.Application.Features.Room.Handlers;

public class GetUserRoomsQueryHandler : BaseHandler<GetUserRoomsQuery, GetUserRoomsResponse, GetUserRoomsQueryHandler>
{
    private readonly IRoomMemberService _roomMemberService;
    private readonly IMapper _mapper;

    public GetUserRoomsQueryHandler(
        IServiceContext context,
        IRoomMemberService roomMemberService,
        IMapper mapper)
        : base(context)
    {
        _roomMemberService = roomMemberService;
        _mapper = mapper;
    }

    public override async Task<GetUserRoomsResponse> Handle(GetUserRoomsQuery request, CancellationToken ct)
    {
        var userRooms = await _roomMemberService.GetUserRoomsWithDetailsAsync(request.UserId, ct);
        
        var userRoomDtos = userRooms.Cast<dynamic>().Select(room => new UserRoomDto(
            room.RoomId,
            room.RoomName,
            room.Avatar,
            room.Type,
            room.MemberRole,
            room.JoinedAt
        )).ToList();
        
        return new GetUserRoomsResponse(userRoomDtos);
    }
}