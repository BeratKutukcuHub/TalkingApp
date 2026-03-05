using TalkingAppMvp.APP.Message.Domain.Entities;
using TalkingAppMvp.App.Shared.Application.Interfaces;

namespace TalkingAppMvp.APP.Message.Application.Interfaces;

public interface IChatMessageService : IGenericService<ChatMessage>
{
    Task<ChatMessage> SendMessageAsync(Guid roomId, Guid senderId, string content, Guid? replyToMessageId, CancellationToken cancellationToken = default);
    Task<List<ChatMessage>> GetRoomMessagesAsync(Guid roomId, int skip, int take, CancellationToken cancellationToken = default);
    Task<int> GetUnreadCountAsync(Guid roomId, Guid userId, CancellationToken cancellationToken = default);
    Task MarkMessagesAsReadAsync(Guid roomId, Guid userId, CancellationToken cancellationToken = default);
}
