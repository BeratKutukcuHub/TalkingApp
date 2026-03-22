using TalkingAppMvp.APP.Message.Domain.Entities;
using TalkingAppMvp.APP.Message.Domain.Enums;
using TalkingAppMvp.App.Shared.Application.Interfaces;

namespace TalkingAppMvp.APP.Message.Application.Interfaces;

public interface IRoomService : IGenericService<Room>
{
    Task<Room> CreateRoomAsync(string name, RoomType type, Guid createdBy, string? avatar = null, CancellationToken cancellationToken = default);
    Task<Room> GetRoomByIdAsync(Guid roomId, CancellationToken cancellationToken = default);
    Task<List<Room>> GetUserRoomsAsync(Guid userId, CancellationToken cancellationToken = default);
    Task UpdateRoomNameAsync(Guid roomId, string newName, CancellationToken cancellationToken = default);
    Task DeactivateRoomAsync(Guid roomId, CancellationToken cancellationToken = default);
    
    // Direct service methods (no MediatR)
    Task<Room> CreateRoomDirectAsync(string name, RoomType type, Guid createdBy, string? avatar = null, CancellationToken cancellationToken = default);
    
    // Admin methods
    Task<List<Room>> GetAllRoomsAsync(CancellationToken cancellationToken = default);
    Task ActivateRoomAsync(Guid roomId, CancellationToken cancellationToken = default);
    Task<RoomStatisticsResult> GetRoomStatisticsAsync(CancellationToken cancellationToken = default);
}

public record RoomStatisticsResult(
    int TotalRooms,
    int ActiveRooms,
    int PrivateRooms,
    int PublicRooms,
    Dictionary<string, int> RoomsByType,
    int TotalMembers,
    double AverageMessagesPerRoom
);
