using Microsoft.EntityFrameworkCore;
using TalkingAppMvp.App.Shared.Infrastructure.Repositories;
using TalkingAppMvp.APP.Message.Application.Interfaces;
using TalkingAppMvp.APP.Message.Domain.Entities;
using TalkingAppMvp.APP.Message.Infrastructure.Persistence;

namespace TalkingAppMvp.APP.Message.Infrastructure.Repositories;

public class ChatMessageRepository : GenericRepository<ChatMessage, MessageDbContext>, IChatMessageRepository
{
    public ChatMessageRepository(MessageDbContext context) : base(context)
    {
    }

    public async Task<List<ChatMessage>> GetRoomMessagesAsync(Guid roomId, int skip, int take, CancellationToken cancellationToken)
    {
        return await Database.Set<ChatMessage>()
            .Where(m => m.RoomId == roomId && !m.IsDeleted)
            .OrderByDescending(m => m.CreatedAt)
            .Skip(skip)
            .Take(take)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<int> GetUnreadCountAsync(Guid roomId, DateTime lastReadAt, CancellationToken cancellationToken)
    {
        return await Database.Set<ChatMessage>()
            .Where(m => m.RoomId == roomId && m.CreatedAt > lastReadAt && !m.IsDeleted)
            .CountAsync(cancellationToken);
    }

    public async Task<List<ChatMessage>> GetMessagesByIdsAsync(List<Guid> messageIds, CancellationToken cancellationToken)
    {
        return await Database.Set<ChatMessage>()
            .Where(m => messageIds.Contains(m.Id) && !m.IsDeleted)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }
}
