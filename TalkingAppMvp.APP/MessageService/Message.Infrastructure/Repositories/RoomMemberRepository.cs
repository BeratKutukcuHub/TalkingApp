using Microsoft.EntityFrameworkCore;
using TalkingAppMvp.App.Shared.Infrastructure.Repositories;
using TalkingAppMvp.APP.Message.Application.Interfaces;
using TalkingAppMvp.APP.Message.Domain.Entities;
using TalkingAppMvp.APP.Message.Infrastructure.Persistence;

namespace TalkingAppMvp.APP.Message.Infrastructure.Repositories;

public class RoomMemberRepository : GenericRepository<RoomMember, MessageDbContext>, IRoomMemberRepository
{
    public RoomMemberRepository(MessageDbContext context) : base(context)
    {
    }

    public async Task<RoomMember?> GetMemberAsync(Guid roomId, Guid userId, CancellationToken cancellationToken)
    {
        return await Database.Set<RoomMember>()
            .FirstOrDefaultAsync(rm => rm.RoomId == roomId && rm.UserId == userId && !rm.IsDeleted, cancellationToken);
    }

    public async Task<List<RoomMember>> GetRoomMembersAsync(Guid roomId, CancellationToken cancellationToken)
    {
        return await Database.Set<RoomMember>()
            .Where(rm => rm.RoomId == roomId && rm.IsActive && !rm.IsDeleted)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<List<Guid>> GetUserRoomIdsAsync(Guid userId, CancellationToken cancellationToken)
    {
        return await Database.Set<RoomMember>()
            .Where(rm => rm.UserId == userId && rm.IsActive && !rm.IsDeleted)
            .Select(rm => rm.RoomId)
            .ToListAsync(cancellationToken);
    }
}
