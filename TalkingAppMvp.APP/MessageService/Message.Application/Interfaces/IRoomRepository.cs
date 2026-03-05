using TalkingAppMvp.APP.Message.Domain.Entities;
using TalkingAppMvp.App.Shared.Application.Interfaces;

namespace TalkingAppMvp.APP.Message.Application.Interfaces;

public interface IRoomRepository : IGenericRepository<Room>
{
    Task<List<Room>> GetUserRoomsAsync(Guid userId, CancellationToken cancellationToken);
    Task<Room?> GetRoomWithMembersAsync(Guid roomId, CancellationToken cancellationToken);
}
