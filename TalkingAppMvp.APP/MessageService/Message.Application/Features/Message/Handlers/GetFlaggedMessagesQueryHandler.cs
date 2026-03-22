using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.APP.Message.Application.Features.Message.Queries_Commands;
using TalkingAppMvp.APP.Message.Application.DTOs;
using TalkingAppMvp.APP.Message.Application.Interfaces;

namespace TalkingAppMvp.APP.Message.Application.Features.Message.Handlers;

public class GetFlaggedMessagesQueryHandler : BaseHandler<GetFlaggedMessagesQuery, List<MessageDto>, GetFlaggedMessagesQueryHandler>
{
    private readonly IChatMessageService _chatMessageService;

    public GetFlaggedMessagesQueryHandler(
        IServiceContext context,
        IChatMessageService chatMessageService)
        : base(context)
    {
        _chatMessageService = chatMessageService;
    }

    public override async Task<List<MessageDto>> Handle(GetFlaggedMessagesQuery request, CancellationToken ct)
    {
        var flaggedMessages = await _chatMessageService.GetFlaggedMessagesAsync(ct);
        
        return flaggedMessages.Select(m => new MessageDto(
            m.Id,
            m.SenderId,
            "Unknown", // Will be populated by cross-service call
            m.Content,
            m.SentAt,
            m.SequenceNumber,
            m.Status,
            m.ReplyToMessageId,
            null // Reply content will be populated if needed
        )).ToList();
    }
}