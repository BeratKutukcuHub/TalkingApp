using MediatR;
using TalkingAppMvp.App.Shared.Application.Interfaces;

namespace TalkingAppMvp.App.Shared.Application.Services;

public class ServiceContext : IServiceContext
{
    public IUnitOfWork UnitOfWork { get; }
    public ICurrentUser CurrentUser { get; }
    public IMediator Mediator { get; }
    public IPublisher Publisher { get; }
    public IMessageBus MessageBus { get; }

    public ServiceContext(
        IUnitOfWork unitOfWork,
        ICurrentUser currentUser,
        IMediator mediator,
        IPublisher publisher,
        IMessageBus messageBus)
    {
        UnitOfWork = unitOfWork;
        CurrentUser = currentUser;
        Mediator = mediator;
        Publisher = publisher;
        MessageBus = messageBus;
    }
}
