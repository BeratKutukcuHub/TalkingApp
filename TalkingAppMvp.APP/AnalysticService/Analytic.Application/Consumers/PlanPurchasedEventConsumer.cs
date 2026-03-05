using MassTransit;
using TalkingAppMvp.APP.Analytics.Application.Interfaces;
using TalkingAppMvp.APP.Shared.Application.Events.Envelope;
using TalkingAppMvp.App.Shared.Application.Events.Message;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Domain;

namespace TalkingAppMvp.APP.Analytics.Application.Consumers;

public class PlanPurchasedEventConsumer : IConsumer<EventEnvelope<PlanPurchasedEvent>>
{
    private readonly IAnalyticsEventService _analyticsEventService;
    private readonly ILogSerilog<PlanPurchasedEventConsumer> _logger;

    public PlanPurchasedEventConsumer(
        IAnalyticsEventService analyticsEventService,
        ILogSerilog<PlanPurchasedEventConsumer> logger)
    {
        _analyticsEventService = analyticsEventService;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<EventEnvelope<PlanPurchasedEvent>> context)
    {
        var envelope = context.Message;
        var logSource = new LogSource(nameof(PlanPurchasedEventConsumer), nameof(Consume));

        _logger.Information($"Received EventEnvelope for EventType: {envelope.EventType}, CorrelationId: {envelope.CorrelationId}", logSource);

        try
        {
            var metadata = new Dictionary<string, string>();
            
            if (!string.IsNullOrEmpty(envelope.Event?.PlanName))
            {
                metadata["PlanName"] = envelope.Event.PlanName;
            }

            var analyticsEvent = AnalyticsEvent.Create(
                envelope.EventType,
                envelope.UserId,
                envelope.CorrelationId,
                metadata.Any() ? metadata : null,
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
