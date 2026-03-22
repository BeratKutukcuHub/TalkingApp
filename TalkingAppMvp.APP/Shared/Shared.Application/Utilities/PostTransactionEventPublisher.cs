using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.App.Shared.Domain;

namespace TalkingAppMvp.App.Shared.Application.Utilities;

public static class PostTransactionEventPublisher
{
    public static async Task PublishEventSafelyAsync<T, TLogger>(
        IMessageBus messageBus,
        T eventData,
        ILogSerilog<TLogger> logger,
        LogSource logSource,
        CancellationToken cancellationToken = default) where T : class
    {
        try
        {
            await messageBus.PublishAsync(eventData, cancellationToken);
        }
        catch (Exception eventEx)
        {
            logger.Error($"Event publishing failed: {eventEx.Message}", eventEx, logSource);
            // Don't rethrow - event publishing failures should not break business operations
        }
    }

    public static async Task PublishMultipleEventsSafelyAsync<T, TLogger>(
        IMessageBus messageBus,
        IEnumerable<T> events,
        ILogSerilog<TLogger> logger,
        LogSource logSource,
        CancellationToken cancellationToken = default) where T : class
    {
        foreach (var eventData in events)
        {
            await PublishEventSafelyAsync(messageBus, eventData, logger, logSource, cancellationToken);
        }
    }
}