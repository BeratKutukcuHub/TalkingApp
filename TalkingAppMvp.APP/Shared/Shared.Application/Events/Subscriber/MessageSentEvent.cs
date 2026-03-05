namespace TalkingAppMvp.App.Shared.Application.Events.Subscriber;

/// <summary>
/// Kullanıcı mesaj gönderdiğinde publish edilir
/// SubscriberService limit kontrolü yapar
/// </summary>
public sealed record MessageSentEvent(
    Guid UserId,
    Guid PlanId,
    DateTime OccurredAt,
    Guid RoomId,
    Guid MessageId) : ISubscriberEvent;
