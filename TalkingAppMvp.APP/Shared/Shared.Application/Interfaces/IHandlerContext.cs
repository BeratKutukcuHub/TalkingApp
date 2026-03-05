using MediatR;

namespace TalkingAppMvp.App.Shared.Application.Interfaces;

public interface IHandlerContext
{
    IMediator Mediator { get; }
    IPublisher Publisher { get; }
}
