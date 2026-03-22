using TalkingAppMvp.App.Shared.Domain;

namespace TalkingAppMvp.APP.Analytics.Application.Interfaces;

public interface IAuditLogRepository
{
    Task<AuditLog> SaveAsync(AuditLog auditLog, CancellationToken cancellationToken = default);
    Task<IEnumerable<AuditLog>> GetByServiceTypeAsync(string serviceType, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);
    Task<IEnumerable<AuditLog>> GetByUserIdAsync(Guid userId, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);
    Task<IEnumerable<AuditLog>> GetByEntityAsync(string entityName, Guid entityId, CancellationToken cancellationToken = default);
    Task<IEnumerable<AuditLog>> GetAllAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default);
}
