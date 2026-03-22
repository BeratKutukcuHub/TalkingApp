using AutoMapper;
using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Message.Application.Features.Room.Queries_Commands;
using TalkingAppMvp.APP.Message.Application.Features.Room.Responses;
using TalkingAppMvp.APP.Message.Application.Interfaces;

namespace TalkingAppMvp.APP.Message.Application.Features.Room.Handlers;

public class GetRoomMessagesQueryHandler : BaseHandler<GetRoomMessagesQuery, GetRoomMessagesResponse, GetRoomMessagesQueryHandler>
{
    private readonly IChatMessageService _chatMessageService;
    private readonly IRoomMemberService _roomMemberService;
    private readonly IMapper _mapper;

    public GetRoomMessagesQueryHandler(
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

    public override async Task<GetRoomMessagesResponse> Handle(GetRoomMessagesQuery request, CancellationToken ct)
    {
        var isMember = await _roomMemberService.IsUserMemberOfRoomAsync(Context.CurrentUser.Id, request.RoomId, ct);
        if (!isMember)
        {
            throw new UnauthorizedAccessException("User is not a member of this room");
        }

        var messages = await _chatMessageService.GetRoomMessagesAsync(request.RoomId, request.Page, request.PageSize, ct);
        var totalCount = await _chatMessageService.GetRoomMessageCountAsync(request.RoomId, ct);
        
        var messageDtos = messages.Select(m => new RoomMessageDto(
            m.Id,
            m.RoomId,
            m.SenderId,
            "Unknown", // SenderUsername will be populated by a separate service call if needed
            m.Content,
            m.SentAt,
            m.Status.ToString()
        )).ToList();
        
        return new GetRoomMessagesResponse(messageDtos, totalCount, request.Page, request.PageSize);
    }
}