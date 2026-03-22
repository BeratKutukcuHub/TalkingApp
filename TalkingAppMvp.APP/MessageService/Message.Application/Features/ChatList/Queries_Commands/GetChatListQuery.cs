using MediatR;
using TalkingAppMvp.APP.Message.Application.DTOs;

namespace TalkingAppMvp.APP.Message.Application.Features.ChatList.Queries_Commands;

public record GetChatListQuery() : IRequest<ChatListResponse>;