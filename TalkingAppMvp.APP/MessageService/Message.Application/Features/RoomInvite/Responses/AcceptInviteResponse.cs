namespace TalkingAppMvp.APP.Message.Application.Features.RoomInvite.Responses;

public record AcceptInviteResponse(
    Guid InviteId,
    Guid RoomId,
    bool Success,
    string Message
);
