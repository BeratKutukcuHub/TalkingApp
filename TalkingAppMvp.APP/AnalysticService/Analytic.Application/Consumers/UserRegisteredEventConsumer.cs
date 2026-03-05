using MassTransit;
using TalkingAppMvp.APP.Analytics.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Events.Mediatr;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Domain;

namespace TalkingAppMvp.APP.Analytics.Application.Consumers;

public class UserRegisteredEventConsumer : IConsumer<UserRegisteredEvent>
{
    private readonly IAnalyticsEventService _analyticsEventService;
    private readonly ILogSerilog<UserRegisteredEventConsumer> _logger;

    public UserRegisteredEventConsumer(
        IAnalyticsEventService analyticsEventService,
        ILogSerilog<UserRegisteredEventConsumer> logger)
    {
        _analyticsEventService = analyticsEventService;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<UserRegisteredEvent> context)
    {
        var message = context.Message;
        var correlationId = context.CorrelationId?.ToString() ?? Guid.NewGuid().ToString();
        var logSource = new LogSource(nameof(UserRegisteredEventConsumer), nameof(Consume));

        _logger.Information($"Received UserRegisteredEvent for user: {message.UserId}, CorrelationId: {correlationId}", logSource);

        try
        {
            var analyticsEvent = AnalyticsEvent.Create(
                eventType: "UserRegistered",
                userId: message.UserId,
                correlationId: correlationId,
                metadata: new Dictionary<string, string>
                {
                    { "Email", message.Email },
                    { "Username", message.Username }
                });

            await _analyticsEventService.RecordEventAsync(analyticsEvent);

            _logger.Information($"Successfully saved UserRegisteredEvent, CorrelationId: {correlationId}", logSource);
        }
        catch (Exception ex)
        {
            _logger.Error($"Exception while processing UserRegisteredEvent: {ex.Message}, CorrelationId: {correlationId}", ex, logSource);
        }
    }
}
