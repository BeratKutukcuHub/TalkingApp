using MediatR;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Identity.Application.Features.Role.Responses;

namespace TalkingAppMvp.APP.Identity.Application.Features.Role.Queries_Commands;

public record GetRoleByNameQuery(string Name) : IRequest<GetRoleResponse?>, ICacheableQuery
{
    public string CacheKey => $"Role:Name:{Name}";
    public int AbsoluteExpirationMinutes => 60;
    public int SlidingExpirationMinutes => 30;
}


