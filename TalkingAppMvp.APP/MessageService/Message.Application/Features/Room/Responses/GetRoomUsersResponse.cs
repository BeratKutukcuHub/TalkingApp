namespace TalkingAppMvp.APP.Message.Application.Features.Room.Responses;

public record GetRoomUsersResponse(List<RoomUserDto> Users);

public record RoomUserDto(
    Guid UserId,
    string Username,
    string Email,
    string Role,
    DateTime JoinedAt,
    bool IsOnline
);