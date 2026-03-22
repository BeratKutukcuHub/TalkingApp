using TalkingAppMvp.APP.Message.Application.DTOs;
using TalkingAppMvp.APP.Message.Application.Features.ChatList.Queries_Commands;
using TalkingAppMvp.APP.Message.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Handlers;
using TalkingAppMvp.App.Shared.Application.Interfaces;

namespace TalkingAppMvp.APP.Message.Application.Features.ChatList.Handlers;

public class GetChatListQueryHandler : BaseHandler<GetChatListQuery, ChatListResponse, GetChatListQueryHandler>
{
    private readonly IChatListService _chatListService;

    public GetChatListQueryHandler(IServiceContext context, IChatListService chatListService)
        : base(context)
    {
        _chatListService = chatListService;
    }

    public override async Task<ChatListResponse> Handle(GetChatListQuery request, CancellationToken cancellationToken)
    {
        var chatList = await _chatListService.GetUserChatListAsync(Context.CurrentUser.Id, cancellationToken);
        return new ChatListResponse(chatList);
    }
}