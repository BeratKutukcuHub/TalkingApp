using MediatR;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Identity.Application.Features.Role.Responses;

namespace TalkingAppMvp.APP.Identity.Application.Features.Role.Queries_Commands;

public record GetUserRolesQuery(Guid UserId) : IRequest<List<GetRoleResponse>>, ICacheableQuery
{
    public string CacheKey => $"User:{UserId}:Roles";
    public int AbsoluteExpirationMinutes => 60;
    public int SlidingExpirationMinutes => 30;
}


