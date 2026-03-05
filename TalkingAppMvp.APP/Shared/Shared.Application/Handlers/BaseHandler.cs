using MediatR;
using TalkingAppMvp.App.Shared.Application.Interfaces;

namespace TalkingAppMvp.App.Shared.Application.Handlers;

public abstract class BaseHandler<TRequest, TResponse, TSource> : IRequestHandler<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
{
    protected readonly IHandlerContext Context;

    protected BaseHandler(IHandlerContext context)
    {
        Context = context;
    }

    public abstract Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken);
}
