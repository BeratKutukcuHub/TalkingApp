namespace TalkingAppMvp.App.Shared.Application.Events.Subscriber;

public sealed record MessageSentSubscriberEvent(
    Guid UserId,
    Guid PlanId,
    DateTime OccurredAt) : ISubscriberEvent;
