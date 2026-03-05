using TalkingAppMvp.App.Shared.Application.Events.Envelope.Metadatas;

namespace TalkingAppMvp.App.Shared.Application.Events.Message;

public sealed record RoomEngagementEvent(Guid UserId, Guid RoomId, string MessageContent) : IEvent;
