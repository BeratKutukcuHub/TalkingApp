using TalkingAppMvp.APP.Message.Domain.Entities;
using TalkingAppMvp.APP.Message.Domain.Enums;
using TalkingAppMvp.App.Shared.Application.Interfaces;

namespace TalkingAppMvp.APP.Message.Application.Interfaces;

public interface IRoomInviteService : IGenericService<RoomInvite>
{
    Task<RoomInvite> CreateInviteAsync(Guid roomId, Guid inviterId, Guid invitedUserId, CancellationToken cancellationToken = default);
    Task<RoomInvite> AcceptInviteAsync(Guid inviteId, Guid userId, CancellationToken cancellationToken = default);
    Task<RoomInvite> RejectInviteAsync(Guid inviteId, Guid userId, CancellationToken cancellationToken = default);
    Task<List<RoomInvite>> GetUserInvitesAsync(Guid userId, InviteStatus? status, CancellationToken cancellationToken = default);
}
