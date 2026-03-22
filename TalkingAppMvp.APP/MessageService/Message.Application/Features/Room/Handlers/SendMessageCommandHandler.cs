using AutoMapper;
using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Message.Application.Features.Room.Queries_Commands;
using TalkingAppMvp.APP.Message.Application.Features.Room.Responses;
using TalkingAppMvp.APP.Message.Application.Interfaces;
using TalkingAppMvp.APP.Message.Domain.Entities;

namespace TalkingAppMvp.APP.Message.Application.Features.Room.Handlers;

public class SendMessageCommandHandler : BaseHandler<SendMessageCommand, SendMessageResponse, SendMessageCommandHandler>
{
    private readonly IChatMessageService _chatMessageService;
    private readonly IRoomMemberService _roomMemberService;
    private readonly IMapper _mapper;

    public SendMessageCommandHandler(
        IServiceContext context,
        IChatMessageService chatMessageService,
        IRoomMemberService roomMemberService,
        IMapper mapper)
        : base(context)
    {
        _chatMessageService = chatMessageService;
        _roomMemberService = roomMemberService;
        _mapper = mapper;
    }

    public override async Task<SendMessageResponse> Handle(SendMessageCommand request, CancellationToken ct)
    {
        var isMember = await _roomMemberService.IsUserMemberOfRoomAsync(Context.CurrentUser.Id, request.RoomId, ct);
        if (!isMember)
        {
            throw new UnauthorizedAccessException("User is not a member of this room");
        }

        var message = ChatMessage.Create(request.RoomId, Context.CurrentUser.Id, request.Content);

        var createdMessage = await _chatMessageService.SendMessageAsync(message, ct);
        
        return new SendMessageResponse(
            createdMessage.Id,
            createdMessage.RoomId,
            createdMessage.Content,
            createdMessage.SentAt
        );
    }
}