namespace TalkingAppMvp.App.Shared.Application.Interfaces;

public interface IMessageBus
{
    Task PublishAsync<T>(T message, CancellationToken cancellationToken = default) where T : class;

    Task SendAsync<T>(T message, CancellationToken cancellationToken = default) where T : class;

    Task SendAsync<T>(Uri destinationAddress, T message, CancellationToken cancellationToken = default) where T : class;
}
