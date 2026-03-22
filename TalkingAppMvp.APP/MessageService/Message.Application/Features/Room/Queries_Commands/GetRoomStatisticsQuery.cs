using MediatR;

namespace TalkingAppMvp.APP.Message.Application.Features.Room.Queries_Commands;

public class GetRoomStatisticsQuery : IRequest<RoomStatisticsDto>
{
}

public record RoomStatisticsDto(
    int TotalRooms,
    int ActiveRooms,
    int PrivateRooms,
    int PublicRooms,
    Dictionary<string, int> RoomsByType,
    int TotalMembers,
    double AverageMessagesPerRoom
);