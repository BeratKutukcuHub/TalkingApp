using TalkingAppMvp.APP.Message.Domain.Entities;
using TalkingAppMvp.APP.Message.Domain.Enums;
using TalkingAppMvp.App.Shared.Application.Interfaces;

namespace TalkingAppMvp.APP.Message.Application.Interfaces;

public interface IRoomInviteRepository : IGenericRepository<RoomInvite>
{
    Task<List<RoomInvite>> GetUserInvitesAsync(Guid userId, InviteStatus? status, CancellationToken cancellationToken);
    Task<RoomInvite?> GetPendingInviteAsync(Guid roomId, Guid invitedUserId, CancellationToken cancellationToken);
}
