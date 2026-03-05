using MediatR;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Identity.Application.Features.User.Responses;

namespace TalkingAppMvp.APP.Identity.Application.Features.User.Queries_Commands;

public record GetUserByIdQuery(Guid Id) : IRequest<GetUserResponse?>, ICacheableQuery
{
    public string CacheKey => $"User:Id:{Id}";
    public int AbsoluteExpirationMinutes => 60;
    public int SlidingExpirationMinutes => 30;
}

