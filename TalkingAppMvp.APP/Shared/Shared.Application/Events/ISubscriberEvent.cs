using MediatR;
using TalkingAppMvp.App.Shared.Application.Events.Envelope.Metadatas;

namespace TalkingAppMvp.App.Shared.Application.Events;

public interface ISubscriberEvent : IEvent, INotification
{
    Guid PlanId { get; }
    DateTime OccurredAt { get; }
}
