namespace TalkingAppMvp.APP.Message.Application.Features.Room.Responses;

public record GetUserRoomsResponse(List<UserRoomDto> Rooms);

public record UserRoomDto(
    Guid RoomId,
    string RoomName,
    string? Avatar,
    string Type,
    string MemberRole,
    DateTime JoinedAt
);