namespace TalkingAppMvp.APP.Message.Application.Features.Room.Responses;

public record GetRoomsResponse(List<RoomDto> Rooms);

public record RoomDto(
    Guid Id,
    string Name,
    string? Avatar,
    string Type,
    DateTime CreatedAt
);