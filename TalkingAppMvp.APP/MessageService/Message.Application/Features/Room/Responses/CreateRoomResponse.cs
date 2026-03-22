namespace TalkingAppMvp.APP.Message.Application.Features.Room.Responses;

public record CreateRoomResponse(
    Guid RoomId,
    string Name,
    string? Avatar,
    DateTime CreatedAt
);
