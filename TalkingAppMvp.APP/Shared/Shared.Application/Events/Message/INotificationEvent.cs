using TalkingAppMvp.App.Shared.Application.Events.Envelope.Metadatas;
using TalkingAppMvp.App.Shared.Domain.Enums;

namespace TalkingAppMvp.App.Shared.Application.Events.Message;

public interface INotificationEvent : IEvent
{
    string RecipientEmail { get; }
    NotificationType NotificationType { get; }
    string FullName { get; }
}
