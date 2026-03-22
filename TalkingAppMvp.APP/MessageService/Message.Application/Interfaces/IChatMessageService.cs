using TalkingAppMvp.APP.Message.Domain.Entities;
using TalkingAppMvp.App.Shared.Application.Interfaces;

namespace TalkingAppMvp.APP.Message.Application.Interfaces;

public interface IChatMessageService : IGenericService<ChatMessage>
{
    Task<ChatMessage> SendMessageAsync(Guid roomId, Guid senderId, string content, Guid? replyToMessageId, CancellationToken cancellationToken = default);
    Task<ChatMessage> SendMessageAsync(ChatMessage message, CancellationToken cancellationToken = default);
    Task<List<ChatMessage>> GetRoomMessagesAsync(Guid roomId, int page, int pageSize, CancellationToken cancellationToken = default);
    Task<int> GetRoomMessageCountAsync(Guid roomId, CancellationToken cancellationToken = default);
    Task<int> GetUnreadCountAsync(Guid roomId, Guid userId, CancellationToken cancellationToken = default);
    Task<int> GetUnreadCountByTimestampAsync(Guid roomId, Guid userId, CancellationToken cancellationToken = default);
    Task MarkMessagesAsReadAsync(Guid roomId, Guid userId, CancellationToken cancellationToken = default);
    
    Task<List<ChatMessage>> GetRoomMessagesBySequenceAsync(Guid roomId, int? fromSequenceNumber = null, int pageSize = 50, CancellationToken cancellationToken = default);
    Task<int> GetNextSequenceNumberAsync(Guid roomId, CancellationToken cancellationToken = default);
    Task<ChatMessage> SendMessageWithSequenceAsync(Guid roomId, Guid senderId, string content, Guid? replyToMessageId, CancellationToken cancellationToken = default);
    
    Task<ChatMessage> SendMessageDirectAsync(Guid roomId, Guid senderId, string content, Guid? replyToMessageId, CancellationToken cancellationToken = default);
    
    Task<List<ChatMessage>> GetFlaggedMessagesAsync(CancellationToken cancellationToken = default);
    Task<MessageStatisticsResult> GetMessageStatisticsAsync(CancellationToken cancellationToken = default);
}

public record MessageStatisticsResult(
    int TotalMessages,
    int TodayMessages,
    int ActiveRooms,
    int FlaggedMessages,
    Dictionary<string, int> MessagesByHour
);
