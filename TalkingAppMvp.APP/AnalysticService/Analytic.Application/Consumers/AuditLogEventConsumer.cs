using MassTransit;
using TalkingAppMvp.APP.Analytics.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Events.Message;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Domain;

namespace TalkingAppMvp.APP.Analytics.Application.Consumers;

public class AuditLogEventConsumer : IConsumer<AuditLogEvent>
{
    private readonly IAuditLogRepository _auditLogRepository;
    private readonly ILogSerilog<AuditLogEventConsumer> _logger;

    public AuditLogEventConsumer(
        IAuditLogRepository auditLogRepository,
        ILogSerilog<AuditLogEventConsumer> logger)
    {
        _auditLogRepository = auditLogRepository;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<AuditLogEvent> context)
    {
        var message = context.Message;
        var correlationId = context.CorrelationId?.ToString() ?? Guid.NewGuid().ToString();
        var logSource = new LogSource(nameof(AuditLogEventConsumer), nameof(Consume));

        _logger.Information($"Received AuditLogEvent from {message.ServiceType} for entity: {message.EntityName}, CorrelationId: {correlationId}", logSource);

        try
        {
            if (!Guid.TryParse(message.EntityId, out var entityId))
            {
                _logger.Warning($"Invalid EntityId format: {message.EntityId}, CorrelationId: {correlationId}", logSource);
                return;
            }

            var auditLog = new AuditLog(
                serviceType: message.ServiceType,
                entityName: message.EntityName,
                entityId: entityId,
                action: message.Action,
                oldValues: message.OldValues,
                newValues: message.NewValues,
                userId: message.UserId,
                ipAddress: message.IpAddress,
                userAgent: message.UserAgent
            );

            await _auditLogRepository.SaveAsync(auditLog);

            _logger.Information($"Successfully saved AuditLog from {message.ServiceType}, CorrelationId: {correlationId}", logSource);
        }
        catch (Exception ex)
        {
            _logger.Error($"Exception while processing AuditLogEvent from {message.ServiceType}: {ex.Message}, CorrelationId: {correlationId}", ex, logSource);
        }
    }
}
