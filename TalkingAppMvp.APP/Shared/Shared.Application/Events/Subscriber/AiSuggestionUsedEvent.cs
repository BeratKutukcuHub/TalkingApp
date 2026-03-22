namespace TalkingAppMvp.App.Shared.Application.Events.Subscriber;

public sealed record AiSuggestionUsedEvent(
    Guid UserId,
    Guid PlanId,
    DateTime OccurredAt,
    string SuggestionType) : ISubscriberEvent;
