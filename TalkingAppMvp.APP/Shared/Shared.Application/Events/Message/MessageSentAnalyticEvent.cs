using TalkingAppMvp.App.Shared.Application.Events.Envelope.Metadatas;

namespace TalkingAppMvp.App.Shared.Application.Events.Message;

public sealed record MessageSentAnalyticEvent(
    Guid UserId,
    Guid RoomId,
    Guid MessageId,
    DateTime SentAt) : IEvent;
