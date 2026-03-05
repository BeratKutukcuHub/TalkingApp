using TalkingAppMvp.App.Shared.Application.Events.Envelope.Metadatas;

namespace TalkingAppMvp.App.Shared.Application.Events.Message;

/// <summary>
/// Genel istatistik için oda oluşturulduğunda publish edilir
/// AnalyticService için
/// </summary>
public sealed record RoomCreatedAnalyticEvent(
    Guid UserId,
    Guid RoomId,
    string RoomType,
    DateTime CreatedAt) : IEvent;
