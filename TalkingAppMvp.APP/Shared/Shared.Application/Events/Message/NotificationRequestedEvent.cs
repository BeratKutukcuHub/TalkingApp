using TalkingAppMvp.App.Shared.Domain.Enums;

namespace TalkingAppMvp.App.Shared.Application.Events.Message;

public sealed record NotificationRequestedEvent(
    Guid UserId,
    string RecipientEmail,
    NotificationType NotificationType,
    string FullName
) : INotificationEvent;
