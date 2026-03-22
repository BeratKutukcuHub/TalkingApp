using TalkingAppMvp.APP.Message.Application.DTOs;
using TalkingAppMvp.APP.Message.Domain.Entities;

namespace TalkingAppMvp.APP.Message.Application.Interfaces;

public interface IChatListService
{
    Task<List<ChatListItemDto>> GetUserChatListAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<ChatListItemDto?> GetChatListItemAsync(Guid userId, Guid roomId, CancellationToken cancellationToken = default);
    Task UpdateChatListOnNewMessageAsync(Guid roomId, ChatMessage message, CancellationToken cancellationToken = default);
}