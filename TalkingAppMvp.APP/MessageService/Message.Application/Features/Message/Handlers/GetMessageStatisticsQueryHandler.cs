using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.APP.Message.Application.Features.Message.Queries_Commands;
using TalkingAppMvp.APP.Message.Application.Interfaces;

namespace TalkingAppMvp.APP.Message.Application.Features.Message.Handlers;

public class GetMessageStatisticsQueryHandler : BaseHandler<GetMessageStatisticsQuery, MessageStatisticsDto, GetMessageStatisticsQueryHandler>
{
    private readonly IChatMessageService _chatMessageService;

    public GetMessageStatisticsQueryHandler(
        IServiceContext context,
        IChatMessageService chatMessageService)
        : base(context)
    {
        _chatMessageService = chatMessageService;
    }

    public override async Task<MessageStatisticsDto> Handle(GetMessageStatisticsQuery request, CancellationToken ct)
    {
        var statistics = await _chatMessageService.GetMessageStatisticsAsync(ct);
        
        return new MessageStatisticsDto(
            statistics.TotalMessages,
            statistics.TodayMessages,
            statistics.ActiveRooms,
            statistics.FlaggedMessages,
            statistics.MessagesByHour
        );
    }
}