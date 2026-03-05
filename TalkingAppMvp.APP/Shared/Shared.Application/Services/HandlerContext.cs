using MediatR;
using TalkingAppMvp.App.Shared.Application.Interfaces;

namespace TalkingAppMvp.App.Shared.Application.Services;

public class HandlerContext : IHandlerContext
{
    public IMediator Mediator { get; }
    public IPublisher Publisher { get; }

    public HandlerContext(
        IMediator mediator,
        IPublisher publisher)
    {
        Mediator = mediator;
        Publisher = publisher;
    }
}
