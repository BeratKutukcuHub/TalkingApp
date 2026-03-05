using MediatR;
using TalkingAppMvp.App.Shared.Application.Events.Envelope.Metadatas;

namespace TalkingAppMvp.App.Shared.Application.Events;

/// <summary>
/// Kullanıcı bazlı event interface'i - SubscriberService için
/// IEvent'ten türer böylece EventEnvelope ile kullanılabilir
/// INotification'dan türer böylece MediatR ile publish edilebilir
/// </summary>
public interface ISubscriberEvent : IEvent, INotification
{
    Guid PlanId { get; }
    DateTime OccurredAt { get; }
}
