namespace TalkingAppMvp.APP.Message.Application.Features.Room.Responses;

public record InviteUserToRoomResponse(
    Guid InviteId,
    Guid RoomId,
    Guid InvitedUserId,
    DateTime InvitedAt
);
