using TalkingAppMvp.APP.Message.Domain.Entities;
using TalkingAppMvp.APP.Message.Domain.Enums;
using TalkingAppMvp.App.Shared.Application.Interfaces;

namespace TalkingAppMvp.APP.Message.Application.Interfaces;

public interface IRoomMemberService : IGenericService<RoomMember>
{
    Task<RoomMember> AddMemberAsync(Guid roomId, Guid userId, MemberRole role, CancellationToken cancellationToken = default);
    Task RemoveMemberAsync(Guid roomId, Guid userId, CancellationToken cancellationToken = default);
    Task UpdateMemberRoleAsync(Guid roomId, Guid userId, MemberRole newRole, CancellationToken cancellationToken = default);
    Task<List<RoomMember>> GetRoomMembersAsync(Guid roomId, CancellationToken cancellationToken = default);
    Task<bool> IsMemberOfRoomAsync(Guid roomId, Guid userId, CancellationToken cancellationToken = default);
    Task<bool> IsUserMemberOfRoomAsync(Guid userId, Guid roomId, CancellationToken cancellationToken = default);
    Task<List<object>> GetUserRoomsWithDetailsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task<List<object>> GetRoomUsersWithDetailsAsync(Guid roomId, CancellationToken cancellationToken = default);
    Task UpdateLastReadAsync(Guid roomId, Guid userId, CancellationToken cancellationToken = default);
    Task UpdateLastReadSequenceAsync(Guid roomId, Guid userId, int lastReadSequenceNumber, CancellationToken cancellationToken = default);
    Task<List<Room>> GetUserRoomsAsync(Guid userId, CancellationToken cancellationToken = default);
    
    // Admin methods
    Task RemoveUserFromRoomAsync(Guid roomId, Guid userId, CancellationToken cancellationToken = default);
}
