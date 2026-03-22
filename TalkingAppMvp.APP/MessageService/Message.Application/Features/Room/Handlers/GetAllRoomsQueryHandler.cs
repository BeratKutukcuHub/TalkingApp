using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.APP.Message.Application.Features.Room.Queries_Commands;
using TalkingAppMvp.APP.Message.Application.Interfaces;

namespace TalkingAppMvp.APP.Message.Application.Features.Room.Handlers;

public class GetAllRoomsQueryHandler : BaseHandler<GetAllRoomsQuery, List<RoomDto>, GetAllRoomsQueryHandler>
{
    private readonly IRoomService _roomService;

    public GetAllRoomsQueryHandler(
        IServiceContext context,
        IRoomService roomService)
        : base(context)
    {
        _roomService = roomService;
    }

    public override async Task<List<RoomDto>> Handle(GetAllRoomsQuery request, CancellationToken ct)
    {
        var rooms = await _roomService.GetAllRoomsAsync(ct);
        
        return rooms.Select(r => new RoomDto(
            r.Id,
            r.Name,
            null, // Description - Room entity doesn't have this property
            r.Avatar,
            r.IsActive,
            r.CreatedAt,
            r.MemberCount,
            0  // Message count will be populated by service if needed
        )).ToList();
    }
}