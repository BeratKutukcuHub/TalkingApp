using MediatR;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Identity.Application.Features.Profile.Responses;

namespace TalkingAppMvp.APP.Identity.Application.Features.Profile.Queries_Commands;

public record GetProfileByUserIdQuery(Guid UserId) : IRequest<GetProfileResponse?>, ICacheableQuery
{
    public string CacheKey => $"Profile:UserId:{UserId}";
    public int AbsoluteExpirationMinutes => 60;
    public int SlidingExpirationMinutes => 30;
}

