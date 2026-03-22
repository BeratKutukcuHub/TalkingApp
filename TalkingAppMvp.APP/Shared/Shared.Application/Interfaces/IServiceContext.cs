using MediatR;

namespace TalkingAppMvp.App.Shared.Application.Interfaces;

public interface IServiceContext
{
    IUnitOfWork UnitOfWork { get; }
    ICurrentUser CurrentUser { get; }
    IMediator Mediator { get; }
    IPublisher Publisher { get; }
    IMessageBus MessageBus { get; }
}
