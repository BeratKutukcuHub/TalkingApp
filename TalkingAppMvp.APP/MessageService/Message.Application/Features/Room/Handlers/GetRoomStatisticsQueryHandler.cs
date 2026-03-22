using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.APP.Message.Application.Features.Room.Queries_Commands;
using TalkingAppMvp.APP.Message.Application.Interfaces;

namespace TalkingAppMvp.APP.Message.Application.Features.Room.Handlers;

public class GetRoomStatisticsQueryHandler : BaseHandler<GetRoomStatisticsQuery, RoomStatisticsDto, GetRoomStatisticsQueryHandler>
{
    private readonly IRoomService _roomService;

    public GetRoomStatisticsQueryHandler(
        IServiceContext context,
        IRoomService roomService)
        : base(context)
    {
        _roomService = roomService;
    }

    public override async Task<RoomStatisticsDto> Handle(GetRoomStatisticsQuery request, CancellationToken ct)
    {
        var statistics = await _roomService.GetRoomStatisticsAsync(ct);
        
        return new RoomStatisticsDto(
            statistics.TotalRooms,
            statistics.ActiveRooms,
            statistics.PrivateRooms,
            statistics.PublicRooms,
            statistics.RoomsByType,
            statistics.TotalMembers,
            statistics.AverageMessagesPerRoom
        );
    }
}