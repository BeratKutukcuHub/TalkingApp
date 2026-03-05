using MediatR;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Identity.Application.Features.Role.Responses;

namespace TalkingAppMvp.APP.Identity.Application.Features.Role.Queries_Commands;

public record GetAllActiveRolesQuery() : IRequest<List<GetRoleResponse>>, ICacheableQuery
{
    public string CacheKey => "Role:Active:All";
    public int AbsoluteExpirationMinutes => 60;
    public int SlidingExpirationMinutes => 30;
}


