using Microsoft.EntityFrameworkCore;
using TalkingAppMvp.APP.Analytics.Application.Interfaces;
using TalkingAppMvp.APP.Analytics.Infrastructure.Persistence;
using TalkingAppMvp.App.Shared.Domain;

namespace TalkingAppMvp.APP.Analytics.Infrastructure.Repositories;

public class AuditLogRepository : IAuditLogRepository
{
    private readonly AnalyticsDbContext _context;

    public AuditLogRepository(AnalyticsDbContext context)
    {
        _context = context;
    }

    public async Task<AuditLog> SaveAsync(AuditLog auditLog, CancellationToken cancellationToken = default)
    {
        await _context.AnalyticsServiceAuditLogs.AddAsync(auditLog, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return auditLog;
    }

    public async Task<IEnumerable<AuditLog>> GetByServiceTypeAsync(string serviceType, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
    {
        return await _context.AnalyticsServiceAuditLogs
            .Where(a => a.ServiceType == serviceType && a.CreatedAt >= startDate && a.CreatedAt <= endDate)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<AuditLog>> GetByUserIdAsync(Guid userId, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
    {
        return await _context.AnalyticsServiceAuditLogs
            .Where(a => a.UserId == userId && a.CreatedAt >= startDate && a.CreatedAt <= endDate)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync(cancellationToken);
    }

    public async Task<IEnumerable<AuditLog>> GetByEntityAsync(string entityName, Guid entityId, CancellationToken cancellationToken = default)
    {
        return await _context.AnalyticsServiceAuditLogs
            .Where(a => a.EntityName == entityName && a.EntityId == entityId)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync(cancellationToken);
    }
}
