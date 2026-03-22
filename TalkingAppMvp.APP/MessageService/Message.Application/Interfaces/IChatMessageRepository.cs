using TalkingAppMvp.APP.Message.Domain.Entities;
using TalkingAppMvp.App.Shared.Application.Interfaces;

namespace TalkingAppMvp.APP.Message.Application.Interfaces;

public interface IChatMessageRepository : IGenericRepository<ChatMessage>
{
    Task<List<ChatMessage>> GetRoomMessagesAsync(Guid roomId, int skip, int take, CancellationToken cancellationToken);
    Task<int> GetRoomMessageCountAsync(Guid roomId, CancellationToken cancellationToken);
    Task<int> GetUnreadCountAsync(Guid roomId, DateTime lastReadAt, CancellationToken cancellationToken);
    Task<List<ChatMessage>> GetMessagesByIdsAsync(List<Guid> messageIds, CancellationToken cancellationToken);
    
    // NEW: Sequential query methods
    Task<List<ChatMessage>> GetRoomMessagesBySequenceAsync(Guid roomId, int? fromSequenceNumber = null, int pageSize = 50, CancellationToken cancellationToken = default);
    Task<int> GetNextSequenceNumberAsync(Guid roomId, CancellationToken cancellationToken);
    Task<int> GetMaxSequenceNumberAsync(Guid roomId, CancellationToken cancellationToken);
    
    // Admin methods
    Task<List<ChatMessage>> GetFlaggedMessagesAsync(CancellationToken cancellationToken);
    Task<int> GetTotalMessageCountAsync(CancellationToken cancellationToken);
    Task<int> GetTodayMessageCountAsync(CancellationToken cancellationToken);
    Task<int> GetFlaggedMessageCountAsync(CancellationToken cancellationToken);
    Task<Dictionary<string, int>> GetMessagesByHourAsync(CancellationToken cancellationToken);
}
