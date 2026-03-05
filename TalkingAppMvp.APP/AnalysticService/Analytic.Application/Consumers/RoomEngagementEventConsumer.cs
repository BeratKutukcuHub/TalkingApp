using MassTransit;
using TalkingAppMvp.APP.Analytics.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Events.Message;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Domain;

namespace TalkingAppMvp.APP.Analytics.Application.Consumers;

public class RoomEngagementEventConsumer : IConsumer<RoomEngagementEvent>
{
    private readonly IAnalyticsEventService _analyticsEventService;
    private readonly ILogSerilog<RoomEngagementEventConsumer> _logger;

    public RoomEngagementEventConsumer(
        IAnalyticsEventService analyticsEventService,
        ILogSerilog<RoomEngagementEventConsumer> logger)
    {
        _analyticsEventService = analyticsEventService;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<RoomEngagementEvent> context)
    {
        var message = context.Message;
        var correlationId = context.CorrelationId?.ToString() ?? Guid.NewGuid().ToString();
        var logSource = new LogSource(nameof(RoomEngagementEventConsumer), nameof(Consume));

        _logger.Information($"Received RoomEngagementEvent for user: {message.UserId}, room: {message.RoomId}, CorrelationId: {correlationId}", logSource);

        try
        {
            var analyticsEvent = AnalyticsEvent.Create(
                eventType: "RoomEngagement",
                userId: message.UserId,
                correlationId: correlationId,
                metadata: new Dictionary<string, string>
                {
                    { "RoomId", message.RoomId.ToString() },
                    { "MessageContent", message.MessageContent }
                });

            await _analyticsEventService.RecordEventAsync(analyticsEvent);

            _logger.Information($"Successfully saved RoomEngagementEvent, CorrelationId: {correlationId}", logSource);
        }
        catch (Exception ex)
        {
            _logger.Error($"Exception while processing RoomEngagementEvent: {ex.Message}, CorrelationId: {correlationId}", ex, logSource);
        }
    }
}
