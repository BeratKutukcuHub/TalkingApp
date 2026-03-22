using Microsoft.EntityFrameworkCore;
using TalkingAppMvp.App.Shared.Infrastructure.Repositories;
using TalkingAppMvp.APP.Message.Application.Interfaces;
using TalkingAppMvp.APP.Message.Domain.Entities;
using TalkingAppMvp.APP.ContextService.Persistence;

namespace TalkingAppMvp.APP.Message.Infrastructure.Repositories;

public class ChatMessageRepository : GenericRepository<ChatMessage, BaseDatabaseContext>, IChatMessageRepository
{
    public ChatMessageRepository(BaseDatabaseContext context) : base(context)
    {
    }

    public async Task<List<ChatMessage>> GetRoomMessagesAsync(Guid roomId, int skip, int take, CancellationToken cancellationToken)
    {
        return await Database.Set<ChatMessage>()
            .Where(m => m.RoomId == roomId && !m.IsDeleted)
            .OrderByDescending(m => m.SentAt)
            .Skip(skip)
            .Take(take)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<int> GetRoomMessageCountAsync(Guid roomId, CancellationToken cancellationToken)
    {
        return await Database.Set<ChatMessage>()
            .Where(m => m.RoomId == roomId && !m.IsDeleted)
            .CountAsync(cancellationToken);
    }

    public async Task<int> GetUnreadCountAsync(Guid roomId, DateTime lastReadAt, CancellationToken cancellationToken)
    {
        return await Database.Set<ChatMessage>()
            .Where(m => m.RoomId == roomId && m.SentAt > lastReadAt && !m.IsDeleted)
            .CountAsync(cancellationToken);
    }

    public async Task<List<ChatMessage>> GetMessagesByIdsAsync(List<Guid> messageIds, CancellationToken cancellationToken)
    {
        return await Database.Set<ChatMessage>()
            .Where(m => messageIds.Contains(m.Id) && !m.IsDeleted)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<List<ChatMessage>> GetRoomMessagesBySequenceAsync(Guid roomId, int? fromSequenceNumber = null, int pageSize = 50, CancellationToken cancellationToken = default)
    {
        var query = Database.Set<ChatMessage>()
            .Where(m => m.RoomId == roomId && !m.IsDeleted);

        if (fromSequenceNumber.HasValue)
        {
            query = query.Where(m => m.SequenceNumber > fromSequenceNumber.Value);
        }

        return await query
            .OrderBy(m => m.SequenceNumber)
            .Take(pageSize)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<int> GetNextSequenceNumberAsync(Guid roomId, CancellationToken cancellationToken)
    {
        var maxSequence = await GetMaxSequenceNumberAsync(roomId, cancellationToken);
        return maxSequence + 1;
    }

    public async Task<int> GetMaxSequenceNumberAsync(Guid roomId, CancellationToken cancellationToken)
    {
        var maxSequence = await Database.Set<ChatMessage>()
            .Where(m => m.RoomId == roomId && !m.IsDeleted)
            .MaxAsync(m => (int?)m.SequenceNumber, cancellationToken);
        
        return maxSequence ?? 0;
    }

    public Task<List<ChatMessage>> GetFlaggedMessagesAsync(CancellationToken cancellationToken)
    {
        // For now, return empty list since ChatMessage doesn't have IsFlagged property
        // This can be implemented when flagging functionality is added
        return Task.FromResult(new List<ChatMessage>());
    }

    public async Task<int> GetTotalMessageCountAsync(CancellationToken cancellationToken)
    {
        return await Database.Set<ChatMessage>()
            .Where(m => !m.IsDeleted)
            .CountAsync(cancellationToken);
    }

    public async Task<int> GetTodayMessageCountAsync(CancellationToken cancellationToken)
    {
        var today = DateTime.UtcNow.Date;
        return await Database.Set<ChatMessage>()
            .Where(m => !m.IsDeleted && m.SentAt >= today)
            .CountAsync(cancellationToken);
    }

    public Task<int> GetFlaggedMessageCountAsync(CancellationToken cancellationToken)
    {
        // For now, return 0 since ChatMessage doesn't have IsFlagged property
        // This can be implemented when flagging functionality is added
        return Task.FromResult(0);
    }

    public async Task<Dictionary<string, int>> GetMessagesByHourAsync(CancellationToken cancellationToken)
    {
        var today = DateTime.UtcNow.Date;
        var result = await Database.Set<ChatMessage>()
            .Where(m => !m.IsDeleted && m.SentAt >= today)
            .GroupBy(m => m.SentAt.Hour)
            .Select(g => new { Hour = g.Key.ToString("D2"), Count = g.Count() })
            .ToListAsync(cancellationToken);

        return result.ToDictionary(x => x.Hour, x => x.Count);
    }
}