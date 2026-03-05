using MediatR;
using TalkingAppMvp.App.Shared.Application.Interfaces;

namespace TalkingAppMvp.App.Shared.Application.Handlers;

public abstract class BaseEventHandler<TRequest, TSource> : INotificationHandler<TRequest>
    where TRequest : INotification
{
    protected readonly IHandlerContext Context;

    protected BaseEventHandler(IHandlerContext context)
    {
        Context = context;
    }

    public abstract Task Handle(TRequest notification, CancellationToken cancellationToken);
}
