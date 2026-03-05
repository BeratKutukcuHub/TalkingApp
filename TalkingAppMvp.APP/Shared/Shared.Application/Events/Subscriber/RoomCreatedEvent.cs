namespace TalkingAppMvp.App.Shared.Application.Events.Subscriber;

/// <summary>
/// Kullanıcı oda oluşturduğunda publish edilir
/// SubscriberService limit kontrolü yapar
/// </summary>
public sealed record RoomCreatedEvent(
    Guid UserId,
    Guid PlanId,
    DateTime OccurredAt,
    Guid RoomId) : ISubscriberEvent;
