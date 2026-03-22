namespace TalkingAppMvp.App.Shared.Application.Events.Message;

public sealed record RoomMemberLeftEvent(
    Guid RoomId,
    Guid UserId,
    DateTime Timestamp
);
