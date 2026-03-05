using MassTransit;
using TalkingAppMvp.APP.Analytics.Application.Interfaces;
using TalkingAppMvp.App.Shared.Application.Events.Mediatr;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Domain;

namespace TalkingAppMvp.APP.Analytics.Application.Consumers;

public class OrderCompletedEventConsumer : IConsumer<OrderCompletedEvent>
{
    private readonly IAnalyticsEventService _analyticsEventService;
    private readonly ILogSerilog<OrderCompletedEventConsumer> _logger;

    public OrderCompletedEventConsumer(
        IAnalyticsEventService analyticsEventService,
        ILogSerilog<OrderCompletedEventConsumer> logger)
    {
        _analyticsEventService = analyticsEventService;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<OrderCompletedEvent> context)
    {
        var message = context.Message;
        var correlationId = context.CorrelationId?.ToString() ?? Guid.NewGuid().ToString();
        var logSource = new LogSource(nameof(OrderCompletedEventConsumer), nameof(Consume));

        _logger.Information($"Received OrderCompletedEvent for order: {message.OrderId}, CorrelationId: {correlationId}", logSource);

        try
        {
            var analyticsEvent = AnalyticsEvent.Create(
                eventType: "OrderCompleted",
                userId: message.UserId,
                correlationId: correlationId,
                metadata: new Dictionary<string, string>
                {
                    { "OrderId", message.OrderId.ToString() }
                },
                amount: message.TotalAmount,
                currency: message.Currency);

            await _analyticsEventService.RecordEventAsync(analyticsEvent);

            _logger.Information($"Successfully saved OrderCompletedEvent, CorrelationId: {correlationId}", logSource);
        }
        catch (Exception ex)
        {
            _logger.Error($"Exception while processing OrderCompletedEvent: {ex.Message}, CorrelationId: {correlationId}", ex, logSource);
        }
    }
}
