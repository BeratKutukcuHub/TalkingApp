using Microsoft.EntityFrameworkCore;
using TalkingAppMvp.App.Shared.Infrastructure.Repositories;
using TalkingAppMvp.APP.Message.Application.Interfaces;
using TalkingAppMvp.APP.Message.Domain.Entities;
using TalkingAppMvp.APP.Message.Infrastructure.Persistence;

namespace TalkingAppMvp.APP.Message.Infrastructure.Repositories;

public class RoomRepository : GenericRepository<Room, MessageDbContext>, IRoomRepository
{
    public RoomRepository(MessageDbContext context) : base(context)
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
}
