namespace TalkingAppMvp.App.Shared.Application.Events.Subscriber;

/// <summary>
/// Kullanıcı AI öneri kullandığında publish edilir
/// SubscriberService limit kontrolü yapar
/// </summary>
public sealed record AiSuggestionUsedEvent(
    Guid UserId,
    Guid PlanId,
    DateTime OccurredAt,
    string SuggestionType) : ISubscriberEvent;
