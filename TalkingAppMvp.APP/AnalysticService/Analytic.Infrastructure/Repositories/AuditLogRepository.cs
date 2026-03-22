using Microsoft.EntityFrameworkCore;
using TalkingAppMvp.APP.Analytics.Application.Interfaces;
using TalkingAppMvp.APP.ContextService.Persistence;
using TalkingAppMvp.App.Shared.Domain;
using TalkingAppMvp.App.Shared.Infrastructure.Repositories;

namespace TalkingAppMvp.APP.Analytics.Infrastructure.Repositories;

public class AuditLogRepository : GenericRepository<AuditLog, BaseDatabaseContext>, IAuditLogRepository
{
    public AuditLogRepository(BaseDatabaseContext context) : base(context)
    {
    }

    public async Task<AuditLog> SaveAsync(AuditLog auditLog, CancellationToken cancellationToken = default)
    {
        await Database.AnalyticsServiceAuditLogs.AddAsync(auditLog, cancellationToken);
        await Database.SaveChangesAsync(cancellationToken);
        return auditLog;
    }

    public async Task<IEnumerable<AuditLog>> GetByServiceTypeAsync(string serviceType, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
    {
        return await Database.AnalyticsServiceAuditLogs
            .Where(a => a.ServiceType == serviceType && a.CreatedAt >= startDate && a.CreatedAt <= endDate)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<AuditLog>> GetByUserIdAsync(Guid userId, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
    {
        return await Database.AnalyticsServiceAuditLogs
            .Where(a => a.UserId == userId && a.CreatedAt >= startDate && a.CreatedAt <= endDate)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<AuditLog>> GetByEntityAsync(string entityName, Guid entityId, CancellationToken cancellationToken = default)
    {
        return await Database.AnalyticsServiceAuditLogs
            .Where(a => a.EntityName == entityName && a.EntityId == entityId)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<AuditLog>> GetAllAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
    {
        return await Database.AnalyticsServiceAuditLogs
            .Where(a => a.CreatedAt >= startDate && a.CreatedAt <= endDate)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync(cancellationToken);
    }
}
