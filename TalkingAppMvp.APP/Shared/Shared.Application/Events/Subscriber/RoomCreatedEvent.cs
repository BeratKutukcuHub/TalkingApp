namespace TalkingAppMvp.App.Shared.Application.Events.Subscriber;

public sealed record RoomCreatedEvent(
    Guid UserId,
    Guid PlanId,
    DateTime OccurredAt,
    Guid RoomId) : ISubscriberEvent;
