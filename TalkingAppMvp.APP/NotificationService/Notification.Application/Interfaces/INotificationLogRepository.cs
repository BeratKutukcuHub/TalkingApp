using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Domain.Enums;
using TalkingAppMvp.APP.Notification.Domain.Entities;

namespace TalkingAppMvp.APP.Notification.Application.Interfaces;

public interface INotificationLogRepository : IGenericRepository<NotificationLog>
{
    Task<List<NotificationLog>> GetUserNotificationsAsync(
        Guid userId,
        CancellationToken cancellationToken);

    Task<List<NotificationLog>> GetNotificationsByTypeAsync(
        NotificationType type,
        DateTime startDate,
        DateTime endDate,
        CancellationToken cancellationToken);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
