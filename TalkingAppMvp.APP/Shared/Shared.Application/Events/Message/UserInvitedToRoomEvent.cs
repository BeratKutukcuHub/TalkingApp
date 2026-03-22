using MediatR;
using TalkingAppMvp.App.Shared.Application.Events.Envelope.Metadatas;

namespace TalkingAppMvp.App.Shared.Application.Events.Message;

public sealed record UserInvitedToRoomEvent(
    Guid UserId,
    Guid InvitedUserId,
    Guid RoomId,
    DateTime InvitedAt) : IEvent, INotification;
