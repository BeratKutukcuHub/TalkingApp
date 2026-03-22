using MassTransit;
using TalkingAppMvp.APP.Shared.Application.Events.Envelope;
using TalkingAppMvp.App.Shared.Application.Events.Message;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Domain;
using TalkingAppMvp.App.Shared.Domain.Enums;
using TalkingAppMvp.APP.Notification.Application.Interfaces;
using TalkingAppMvp.APP.Notification.Domain.Entities;

namespace TalkingAppMvp.APP.Notification.Application.Consumers;

public class NotificationRequestedEventConsumer : IConsumer<EventEnvelope<NotificationRequestedEvent>>
{
    private readonly IEmailService _emailService;
    private readonly ITemplateEngine _templateEngine;
    private readonly INotificationLogRepository _notificationLogRepository;
    private readonly ILogSerilog<NotificationRequestedEventConsumer> _logger;
    private readonly IMessageBus _messageBus;

    public NotificationRequestedEventConsumer(
        IEmailService emailService,
        ITemplateEngine templateEngine,
        INotificationLogRepository notificationLogRepository,
        ILogSerilog<NotificationRequestedEventConsumer> logger,
        IMessageBus messageBus)
    {
        _emailService = emailService;
        _templateEngine = templateEngine;
        _notificationLogRepository = notificationLogRepository;
        _logger = logger;
        _messageBus = messageBus;
    }

    public async Task Consume(ConsumeContext<EventEnvelope<NotificationRequestedEvent>> context)
    {
        var envelope = context.Message;
        var notification = envelope.Event;
        var correlationId = envelope.CorrelationId;
        var logSource = new LogSource(nameof(NotificationRequestedEventConsumer), nameof(Consume));

        var notificationLog = new NotificationLog(
            notification.UserId,
            notification.RecipientEmail,
            notification.NotificationType
        );

        try
        {
            var templateName = GetTemplateName(notification.NotificationType);
            var subject = GetEmailSubject(notification.NotificationType);
            var model = BuildTemplateModel(notification);

            var htmlBody = await _templateEngine.RenderTemplateAsync(templateName, model);
            await _emailService.SendEmailAsync(notification.RecipientEmail, subject, htmlBody);

            notificationLog.MarkAsSent();
            await _notificationLogRepository.AddAsync(notificationLog, context.CancellationToken);

            try
            {
                await _messageBus.PublishAsync(new AuditLogEvent(
                    ServiceType: "Notification",
                    EntityName: nameof(NotificationLog),
                    EntityId: notificationLog.Id.ToString(),
                    Action: "SENT",
                    OldValues: null,
                    NewValues: $"Type: {notification.NotificationType}, RecipientEmail: {notification.RecipientEmail}",
                    UserId: notification.UserId,
                    IpAddress: null,
                    UserAgent: null
                ), context.CancellationToken);
            }
            catch (Exception auditEx)
            {
                _logger.Error($"Audit log publishing failed: {auditEx.Message}", auditEx, logSource);
            }

            _logger.Information(
                $"Successfully processed notification request for user {notification.UserId}, Type: {notification.NotificationType}, CorrelationId: {correlationId}",
                logSource
            );
        }
        catch (Exception ex)
        {
            notificationLog.MarkAsFailed(ex.Message);
            await _notificationLogRepository.AddAsync(notificationLog, context.CancellationToken);

            try
            {
                await _messageBus.PublishAsync(new AuditLogEvent(
                    ServiceType: "Notification",
                    EntityName: nameof(NotificationLog),
                    EntityId: notificationLog.Id.ToString(),
                    Action: "FAILED",
                    OldValues: null,
                    NewValues: $"Type: {notification.NotificationType}, ErrorMessage: {ex.Message}",
                    UserId: notification.UserId,
                    IpAddress: null,
                    UserAgent: null
                ), context.CancellationToken);
            }
            catch (Exception auditEx)
            {
                _logger.Error($"Audit log publishing failed: {auditEx.Message}", auditEx, logSource);
            }

            _logger.Error(
                $"Failed to process notification request for user {notification.UserId}, Type: {notification.NotificationType}, CorrelationId: {correlationId}",
                ex,
                logSource
            );
        }
    }

    private string GetTemplateName(NotificationType type)
    {
        return type switch
        {
            NotificationType.UserRegistered => "UserRegistered",
            NotificationType.PlanPurchased => "PlanPurchased",
            NotificationType.QuotaExceeded => "QuotaExceeded",
            NotificationType.InactiveUser => "InactiveUser",
            NotificationType.TrialExpiring => "TrialExpiring",
            NotificationType.ProfileUpdated => "ProfileUpdated",
            NotificationType.SecurityChange => "SecurityChange",
            _ => throw new ArgumentException($"Unknown notification type: {type}")
        };
    }

    private string GetEmailSubject(NotificationType type)
    {
        return type switch
        {
            NotificationType.UserRegistered => "Welcome to TalkingApp!",
            NotificationType.PlanPurchased => "Plan Purchase Confirmation",
            NotificationType.QuotaExceeded => "Quota Exceeded",
            NotificationType.InactiveUser => "We Miss You!",
            NotificationType.TrialExpiring => "Trial Expiring Soon",
            NotificationType.ProfileUpdated => "Profile Updated",
            NotificationType.SecurityChange => "Security Change Alert",
            _ => "Notification"
        };
    }

    private object BuildTemplateModel(NotificationRequestedEvent notification)
    {
        return new
        {
            FullName = notification.FullName,
            RecipientEmail = notification.RecipientEmail,
            Year = DateTime.UtcNow.Year
        };
    }
}
