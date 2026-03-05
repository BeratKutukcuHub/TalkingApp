using TalkingAppMvp.APP.Message.Domain.Entities;
using TalkingAppMvp.App.Shared.Application.Interfaces;

namespace TalkingAppMvp.APP.Message.Application.Interfaces;

public interface IRoomMemberRepository : IGenericRepository<RoomMember>
{
    Task<List<RoomMember>> GetRoomMembersAsync(Guid roomId, CancellationToken cancellationToken);
    Task<RoomMember?> GetMemberAsync(Guid roomId, Guid userId, CancellationToken cancellationToken);
    Task<List<Guid>> GetUserRoomIdsAsync(Guid userId, CancellationToken cancellationToken);
}
