using Microsoft.EntityFrameworkCore;
using TalkingAppMvp.App.Shared.Infrastructure.Repositories;
using TalkingAppMvp.APP.Message.Application.Interfaces;
using TalkingAppMvp.APP.Message.Domain.Entities;
using TalkingAppMvp.APP.Message.Domain.Enums;
using TalkingAppMvp.APP.ContextService.Persistence;

namespace TalkingAppMvp.APP.Message.Infrastructure.Repositories;

public class RoomInviteRepository : GenericRepository<RoomInvite, BaseDatabaseContext>, IRoomInviteRepository
{
    public RoomInviteRepository(BaseDatabaseContext context) : base(context)
    {
    }

    public async Task<List<RoomInvite>> GetUserInvitesAsync(Guid userId, InviteStatus? status, CancellationToken cancellationToken)
    {
        var query = Database.Set<RoomInvite>()
            .Where(ri => ri.InvitedUserId == userId && !ri.IsDeleted);

        if (status.HasValue)
        {
            query = query.Where(ri => ri.Status == status.Value);
        }

        return await query
            .OrderByDescending(ri => ri.InvitedAt)
            .AsNoTracking()
            .ToListAsync(cancellationToken);
    }

    public async Task<RoomInvite?> GetPendingInviteAsync(Guid roomId, Guid invitedUserId, CancellationToken cancellationToken)
    {
        return await Database.Set<RoomInvite>()
            .FirstOrDefaultAsync(ri => ri.RoomId == roomId 
                && ri.InvitedUserId == invitedUserId 
                && ri.Status == InviteStatus.Pending 
                && !ri.IsDeleted, cancellationToken);
    }
}
