using TalkingAppMvp.APP.Message.Application.DTOs;
using TalkingAppMvp.APP.Message.Application.Features.Message.Queries_Commands;
using TalkingAppMvp.APP.Message.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.App.Shared.Application.Interfaces;

namespace TalkingAppMvp.APP.Message.Application.Features.Message.Handlers;

public class GetRoomMessagesBySequenceQueryHandler : BaseHandler<GetRoomMessagesBySequenceQuery, RoomMessagesResponse, GetRoomMessagesBySequenceQueryHandler>
{
    private readonly IChatMessageService _chatMessageService;

    public GetRoomMessagesBySequenceQueryHandler(IServiceContext context, IChatMessageService chatMessageService)
        : base(context)
    {
        _chatMessageService = chatMessageService;
    }

    public override async Task<RoomMessagesResponse> Handle(GetRoomMessagesBySequenceQuery request, CancellationToken cancellationToken)
    {
        var messages = await _chatMessageService.GetRoomMessagesBySequenceAsync(
            request.RoomId, 
            request.FromSequence, 
            request.ToSequence, 
            cancellationToken);

        var messageDtos = messages.Select(m => new MessageDto(
            m.Id,
            m.SenderId,
            $"User_{m.SenderId.ToString()[..8]}", // Placeholder for sender name
            m.Content,
            m.SentAt,
            m.SequenceNumber,
            m.Status,
            m.ReplyToMessageId,
            null // Placeholder for reply content
        )).ToList();

        var maxSequence = await _chatMessageService.GetNextSequenceNumberAsync(request.RoomId, cancellationToken) - 1;
        var hasMore = request.ToSequence < maxSequence;

        return new RoomMessagesResponse(messageDtos, request.FromSequence, request.ToSequence, hasMore);
    }
}