using MassTransit;
using TalkingAppMvp.APP.Analytics.Application.Interfaces;
using TalkingAppMvp.APP.Shared.Application.Events.Envelope;
using TalkingAppMvp.App.Shared.Application.Events.Message;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Domain;

namespace TalkingAppMvp.APP.Analytics.Application.Consumers;

public class PlanRepurchasedEventConsumer : IConsumer<EventEnvelope<PlanRepurchasedEvent>>
{
    private readonly IAnalyticsEventService _analyticsEventService;
    private readonly ILogSerilog<PlanRepurchasedEventConsumer> _logger;

    public PlanRepurchasedEventConsumer(
        IAnalyticsEventService analyticsEventService,
        ILogSerilog<PlanRepurchasedEventConsumer> logger)
    {
        _analyticsEventService = analyticsEventService;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<EventEnvelope<PlanRepurchasedEvent>> context)
    {
        var envelope = context.Message;
        var logSource = new LogSource(nameof(PlanRepurchasedEventConsumer), nameof(Consume));

        _logger.Information($"Received EventEnvelope for EventType: {envelope.EventType}, CorrelationId: {envelope.CorrelationId}", logSource);

        try
        {
            var analyticsEvent = AnalyticsEvent.Create(
                envelope.EventType,
                envelope.UserId,
                envelope.CorrelationId,
                null,
                envelope.Amount,
                envelope.Currency);

            await _analyticsEventService.RecordEventAsync(analyticsEvent);

            _logger.Information($"Successfully saved analytics event for EventType: {envelope.EventType}, CorrelationId: {envelope.CorrelationId}", logSource);
        }
        catch (Exception ex)
        {
            _logger.Error($"Exception while processing EventEnvelope: {ex.Message}, CorrelationId: {envelope.CorrelationId}", ex, logSource);
        }
    }
}
