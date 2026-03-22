namespace TalkingAppMvp.APP.Message.Application.Features.RoomInvite.Responses;

public record RejectInviteResponse(
    Guid InviteId,
    bool Success,
    string Message
);