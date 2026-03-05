using Microsoft.EntityFrameworkCore;
using TalkingAppMvp.App.Shared.Domain.Enums;
using TalkingAppMvp.App.Shared.Infrastructure.Repositories;
using TalkingAppMvp.APP.Notification.Application.Interfaces;
using TalkingAppMvp.APP.Notification.Domain.Entities;
using TalkingAppMvp.APP.Notification.Infrastructure.Persistence;

namespace TalkingAppMvp.APP.Notification.Infrastructure.Repositories;

public class NotificationLogRepository : GenericRepository<NotificationLog, NotificationDbContext>, INotificationLogRepository
{
    public NotificationLogRepository(NotificationDbContext context) : base(context)
    {
    }

    public async Task<List<NotificationLog>> GetUserNotificationsAsync(
        Guid userId,
        CancellationToken cancellationToken)
    {
        return await Database.NotificationLogs
            .Where(n => n.UserId == userId)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<List<NotificationLog>> GetNotificationsByTypeAsync(
        NotificationType type,
        DateTime startDate,
        DateTime endDate,
        CancellationToken cancellationToken)
    {
        return await Database.NotificationLogs
            .Where(n => n.Type == type && n.CreatedAt >= startDate && n.CreatedAt <= endDate)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task SaveChangesAsync(CancellationToken cancellationToken)
    {
        await Database.SaveChangesAsync(cancellationToken);
    }
}
