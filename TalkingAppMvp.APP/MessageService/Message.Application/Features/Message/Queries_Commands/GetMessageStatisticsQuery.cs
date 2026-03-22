using MediatR;

namespace TalkingAppMvp.APP.Message.Application.Features.Message.Queries_Commands;

public class GetMessageStatisticsQuery : IRequest<MessageStatisticsDto>
{
}

public record MessageStatisticsDto(
    int TotalMessages,
    int TodayMessages,
    int ActiveRooms,
    int FlaggedMessages,
    Dictionary<string, int> MessagesByHour
);