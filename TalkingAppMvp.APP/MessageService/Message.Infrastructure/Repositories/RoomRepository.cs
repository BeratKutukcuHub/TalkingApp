using Microsoft.EntityFrameworkCore;
using TalkingAppMvp.App.Shared.Infrastructure.Repositories;
using TalkingAppMvp.APP.Message.Application.Interfaces;
using TalkingAppMvp.APP.Message.Domain.Entities;
using TalkingAppMvp.APP.ContextService.Persistence;

namespace TalkingAppMvp.APP.Message.Infrastructure.Repositories;

public class RoomRepository : GenericRepository<Room, BaseDatabaseContext>, IRoomRepository
{
    public RoomRepository(BaseDatabaseContext context) : base(context)
    {
    }

    public async Task<List<Room>> GetUserRoomsAsync(Guid userId, CancellationToken cancellationToken)
    {
        var roomIds = await Database.Set<RoomMember>()
            .Where(rm => rm.UserId == userId && rm.IsActive && !rm.IsDeleted)
            .Select(rm => rm.RoomId)
            .ToListAsync(cancellationToken);

        return await Database.Set<Room>()
            .Where(r => roomIds.Contains(r.Id) && r.IsActive && !r.IsDeleted)
            .OrderByDescending(r => r.LastMessageAt)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<Room?> GetRoomWithMembersAsync(Guid roomId, CancellationToken cancellationToken)
    {
        return await Database.Set<Room>()
            .Include(r => r.Members)
            .FirstOrDefaultAsync(r => r.Id == roomId && r.IsActive && !r.IsDeleted, cancellationToken);
    }

    public async Task<int> GetTotalRoomCountAsync(CancellationToken cancellationToken)
    {
        return await Database.Set<Room>()
            .Where(r => !r.IsDeleted)
            .CountAsync(cancellationToken);
    }

    public async Task<int> GetActiveRoomCountAsync(CancellationToken cancellationToken)
    {
        return await Database.Set<Room>()
            .Where(r => !r.IsDeleted && r.IsActive)
            .CountAsync(cancellationToken);
    }

    public async Task<int> GetPrivateRoomCountAsync(CancellationToken cancellationToken)
    {
        return await Database.Set<Room>()
            .Where(r => !r.IsDeleted && r.Type == Domain.Enums.RoomType.Direct)
            .CountAsync(cancellationToken);
    }

    public async Task<Dictionary<string, int>> GetRoomsByTypeAsync(CancellationToken cancellationToken)
    {
        var result = await Database.Set<Room>()
            .Where(r => !r.IsDeleted)
            .GroupBy(r => r.Type)
            .Select(g => new { Type = g.Key.ToString(), Count = g.Count() })
            .ToListAsync(cancellationToken);

        return result.ToDictionary(x => x.Type, x => x.Count);
    }

    public async Task<double> GetAverageMessagesPerRoomAsync(CancellationToken cancellationToken)
    {
        var totalRooms = await GetTotalRoomCountAsync(cancellationToken);
        if (totalRooms == 0) return 0;

        var totalMessages = await Database.Set<ChatMessage>()
            .Where(m => !m.IsDeleted)
            .CountAsync(cancellationToken);

        return (double)totalMessages / totalRooms;
    }
}
