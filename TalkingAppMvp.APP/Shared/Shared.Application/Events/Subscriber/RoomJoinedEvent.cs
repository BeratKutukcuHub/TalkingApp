namespace TalkingAppMvp.App.Shared.Application.Events.Subscriber;

public sealed record RoomJoinedEvent(
    Guid UserId,
    Guid PlanId,
    DateTime OccurredAt,
    Guid RoomId) : ISubscriberEvent;
