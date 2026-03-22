using Microsoft.EntityFrameworkCore;
using TalkingAppMvp.App.Shared.Infrastructure.Repositories;
using TalkingAppMvp.APP.Message.Application.Interfaces;
using TalkingAppMvp.APP.Message.Domain.Entities;
using TalkingAppMvp.APP.ContextService.Persistence;

namespace TalkingAppMvp.APP.Message.Infrastructure.Repositories;

public class RoomMemberRepository : GenericRepository<RoomMember, BaseDatabaseContext>, IRoomMemberRepository
{
    public RoomMemberRepository(BaseDatabaseContext context) : base(context)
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

    public async Task<List<Room>> GetUserRoomsAsync(Guid userId, CancellationToken cancellationToken)
    {
        var roomIds = await GetUserRoomIdsAsync(userId, cancellationToken);
        
        return await Database.Set<Room>()
            .Where(r => roomIds.Contains(r.Id) && !r.IsDeleted)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<List<object>> GetUserRoomsWithDetailsAsync(Guid userId, CancellationToken cancellationToken)
    {
        var query = from rm in Database.Set<RoomMember>()
                    join r in Database.Set<Room>() on rm.RoomId equals r.Id
                    where rm.UserId == userId && rm.IsActive && !rm.IsDeleted && !r.IsDeleted
                    select new
                    {
                        RoomId = r.Id,
                        RoomName = r.Name,
                        Avatar = r.Avatar,
                        Type = r.Type.ToString(),
                        MemberCount = r.MemberCount,
                        LastMessageAt = r.LastMessageAt,
                        IsActive = r.IsActive,
                        MemberRole = rm.Role.ToString(),
                        JoinedAt = rm.CreatedAt
                    };

        var result = await query.AsNoTracking().ToListAsync(cancellationToken);
        return result.Cast<object>().ToList();
    }

    public async Task<List<object>> GetRoomUsersWithDetailsAsync(Guid roomId, CancellationToken cancellationToken)
    {
        var query = from rm in Database.Set<RoomMember>()
                    where rm.RoomId == roomId && rm.IsActive && !rm.IsDeleted
                    select new
                    {
                        UserId = rm.UserId,
                        Username = "",
                        Email = "",
                        Role = rm.Role.ToString(),
                        JoinedAt = rm.CreatedAt,
                        IsOnline = false
                    };

        var result = await query.AsNoTracking().ToListAsync(cancellationToken);
        return result.Cast<object>().ToList();
    }

    public async Task<int> GetTotalMemberCountAsync(CancellationToken cancellationToken)
    {
        return await Database.Set<RoomMember>()
            .Where(rm => rm.IsActive && !rm.IsDeleted)
            .CountAsync(cancellationToken);
    }
}
