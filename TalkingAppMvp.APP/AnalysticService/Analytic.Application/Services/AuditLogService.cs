using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Domain;
using TalkingAppMvp.APP.Analytics.Application.Interfaces;

namespace TalkingAppMvp.APP.Analytics.Application.Services;

public class AuditLogService : IAuditLogService
{
    private readonly IAuditLogRepository _auditLogRepository;
    private readonly ILogSerilog<AuditLogService> _logger;

    public AuditLogService(
        IAuditLogRepository auditLogRepository,
        ILogSerilog<AuditLogService> logger)
    {
        _auditLogRepository = auditLogRepository;
        _logger = logger;
    }

    public async Task<IEnumerable<AuditLog>> GetByServiceTypeAsync(string serviceType, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(AuditLogService), nameof(GetByServiceTypeAsync));
        _logger.Information($"Getting audit logs for service type: {serviceType}", logSource);
        
        return await _auditLogRepository.GetByServiceTypeAsync(serviceType, startDate, endDate, cancellationToken);
    }

    public async Task<IEnumerable<AuditLog>> GetByUserIdAsync(Guid userId, DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(AuditLogService), nameof(GetByUserIdAsync));
        _logger.Information($"Getting audit logs for user: {userId}", logSource);
        
        return await _auditLogRepository.GetByUserIdAsync(userId, startDate, endDate, cancellationToken);
    }

    public async Task<IEnumerable<AuditLog>> GetByEntityAsync(string entityName, Guid entityId, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(AuditLogService), nameof(GetByEntityAsync));
        _logger.Information($"Getting audit logs for entity: {entityName}, ID: {entityId}", logSource);
        
        return await _auditLogRepository.GetByEntityAsync(entityName, entityId, cancellationToken);
    }

    public async Task<IEnumerable<AuditLog>> GetAllAsync(DateTime startDate, DateTime endDate, CancellationToken cancellationToken = default)
    {
        var logSource = new LogSource(nameof(AuditLogService), nameof(GetAllAsync));
        _logger.Information($"Getting all audit logs from {startDate} to {endDate}", logSource);
        
        return await _auditLogRepository.GetAllAsync(startDate, endDate, cancellationToken);
    }
}