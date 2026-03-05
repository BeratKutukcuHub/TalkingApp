using TalkingAppMvp.APP.Message.Domain.Entities;
using TalkingAppMvp.App.Shared.Application.Interfaces;

namespace TalkingAppMvp.APP.Message.Application.Interfaces;

public interface IChatMessageRepository : IGenericRepository<ChatMessage>
{
    Task<List<ChatMessage>> GetRoomMessagesAsync(Guid roomId, int skip, int take, CancellationToken cancellationToken);
    Task<int> GetUnreadCountAsync(Guid roomId, DateTime lastReadAt, CancellationToken cancellationToken);
    Task<List<ChatMessage>> GetMessagesByIdsAsync(List<Guid> messageIds, CancellationToken cancellationToken);
}
