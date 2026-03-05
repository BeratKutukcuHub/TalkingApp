using MassTransit;
using TalkingAppMvp.App.Shared.Application.Interfaces;

namespace TalkingAppMvp.App.Shared.Infrastructure.Concrete;

public class MessageBus : IMessageBus
{
    private readonly IPublishEndpoint _publishEndpoint;
    private readonly ISendEndpointProvider _sendEndpointProvider;
    private readonly ILogSerilog<MessageBus> _logger;

    public MessageBus(
        IPublishEndpoint publishEndpoint,
        ISendEndpointProvider sendEndpointProvider,
        ILogSerilog<MessageBus> logger)
    {
        _publishEndpoint = publishEndpoint;
        _sendEndpointProvider = sendEndpointProvider;
        _logger = logger;
    }

    public async Task PublishAsync<T>(T message, CancellationToken cancellationToken = default) where T : class
    {
        try
        {
            var logSource = new LogSource(nameof(MessageBus), nameof(PublishAsync));
            _logger.Information("Publishing message of type {MessageType}", logSource, typeof(T).Name);

            await _publishEndpoint.Publish(message, cancellationToken);

            _logger.Information("Successfully published message of type {MessageType}", logSource, typeof(T).Name);
        }
        catch (Exception ex)
        {
            var logSource = new LogSource(nameof(MessageBus), nameof(PublishAsync));
            _logger.Error("Failed to publish message of type {MessageType}", ex, logSource, typeof(T).Name);
            throw;
        }
    }

    public async Task SendAsync<T>(T message, CancellationToken cancellationToken = default) where T : class
    {
        try
        {
            var logSource = new LogSource(nameof(MessageBus), nameof(SendAsync));
            _logger.Information("Sending message of type {MessageType}", logSource, typeof(T).Name);

            var endpoint = await _sendEndpointProvider.GetSendEndpoint(new Uri($"queue:{typeof(T).Name}"));
            await endpoint.Send(message, cancellationToken);

            _logger.Information("Successfully sent message of type {MessageType}", logSource, typeof(T).Name);
        }
        catch (Exception ex)
        {
            var logSource = new LogSource(nameof(MessageBus), nameof(SendAsync));
            _logger.Error("Failed to send message of type {MessageType}", ex, logSource, typeof(T).Name);
            throw;
        }
    }

    public async Task SendAsync<T>(Uri destinationAddress, T message, CancellationToken cancellationToken = default) where T : class
    {
        try
        {
            var logSource = new LogSource(nameof(MessageBus), nameof(SendAsync));
            _logger.Information("Sending message of type {MessageType} to {Destination}", logSource, typeof(T).Name, destinationAddress);

            var endpoint = await _sendEndpointProvider.GetSendEndpoint(destinationAddress);
            await endpoint.Send(message, cancellationToken);

            _logger.Information("Successfully sent message of type {MessageType} to {Destination}", logSource, typeof(T).Name, destinationAddress);
        }
        catch (Exception ex)
        {
            var logSource = new LogSource(nameof(MessageBus), nameof(SendAsync));
            _logger.Error("Failed to send message of type {MessageType} to {Destination}", ex, logSource, typeof(T).Name, destinationAddress);
            throw;
        }
    }
}
