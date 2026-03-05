using MassTransit;
using TalkingAppMvp.APP.Analytics.Application.Interfaces;
using TalkingAppMvp.APP.Shared.Application.Events.Envelope;
using TalkingAppMvp.App.Shared.Application.Events.Message;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Domain;

namespace TalkingAppMvp.APP.Analytics.Application.Consumers;

public class AIProposalAcceptedEventConsumer : IConsumer<EventEnvelope<AIProposalAcceptedEvent>>
{
    private readonly IAnalyticsEventService _analyticsEventService;
    private readonly ILogSerilog<AIProposalAcceptedEventConsumer> _logger;

    public AIProposalAcceptedEventConsumer(
        IAnalyticsEventService analyticsEventService,
        ILogSerilog<AIProposalAcceptedEventConsumer> logger)
    {
        _analyticsEventService = analyticsEventService;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<EventEnvelope<AIProposalAcceptedEvent>> context)
    {
        var envelope = context.Message;
        var logSource = new LogSource(nameof(AIProposalAcceptedEventConsumer), nameof(Consume));

        _logger.Information($"Received EventEnvelope for EventType: {envelope.EventType}, CorrelationId: {envelope.CorrelationId}", logSource);

        try
        {
            var analyticsEvent = AnalyticsEvent.Create(
                envelope.EventType,
                envelope.UserId,
                envelope.CorrelationId);

            await _analyticsEventService.RecordEventAsync(analyticsEvent);

            _logger.Information($"Successfully saved analytics event for EventType: {envelope.EventType}, CorrelationId: {envelope.CorrelationId}", logSource);
        }
        catch (Exception ex)
        {
            _logger.Error($"Exception while processing EventEnvelope: {ex.Message}, CorrelationId: {envelope.CorrelationId}", ex, logSource);
        }
    }
}
