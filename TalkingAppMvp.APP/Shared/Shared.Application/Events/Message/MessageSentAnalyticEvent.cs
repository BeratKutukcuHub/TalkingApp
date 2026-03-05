using TalkingAppMvp.App.Shared.Application.Events.Envelope.Metadatas;

namespace TalkingAppMvp.App.Shared.Application.Events.Message;

/// <summary>
/// Genel istatistik için mesaj gönderildiğinde publish edilir
/// AnalyticService için
/// </summary>
public sealed record MessageSentAnalyticEvent(
    Guid UserId,
    Guid RoomId,
    Guid MessageId,
    DateTime SentAt) : IEvent;
