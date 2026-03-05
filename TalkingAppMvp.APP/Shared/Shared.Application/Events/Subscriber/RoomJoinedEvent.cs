namespace TalkingAppMvp.App.Shared.Application.Events.Subscriber;

/// <summary>
/// Kullanıcı odaya katıldığında publish edilir
/// SubscriberService limit kontrolü yapar
/// </summary>
public sealed record RoomJoinedEvent(
    Guid UserId,
    Guid PlanId,
    DateTime OccurredAt,
    Guid RoomId) : ISubscriberEvent;
