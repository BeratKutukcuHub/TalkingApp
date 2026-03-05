using TalkingAppMvp.App.Shared.Domain;
using TalkingAppMvp.App.Shared.Domain.Enums;
using TalkingAppMvp.APP.Notification.Domain.Enums;

namespace TalkingAppMvp.APP.Notification.Domain.Entities;

public class NotificationLog : AggregateRoot
{
    public Guid UserId { get; private set; }
    public string RecipientEmail { get; private set; }
    public NotificationType Type { get; private set; }
    public NotificationStatus Status { get; private set; }
    public string? ErrorMessage { get; private set; }
    public DateTime? SentAt { get; private set; }

    private NotificationLog() { }

    public NotificationLog(Guid userId, string recipientEmail, NotificationType type)
    {
        Id = Guid.NewGuid();
        UserId = userId;
        RecipientEmail = recipientEmail;
        Type = type;
        Status = NotificationStatus.Pending;
        CreatedAt = DateTime.UtcNow;
    }

    public void MarkAsSent()
    {
        Status = NotificationStatus.Sent;
        SentAt = DateTime.UtcNow;
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkAsFailed(string errorMessage)
    {
        Status = NotificationStatus.Failed;
        ErrorMessage = errorMessage;
        UpdatedAt = DateTime.UtcNow;
    }
}
