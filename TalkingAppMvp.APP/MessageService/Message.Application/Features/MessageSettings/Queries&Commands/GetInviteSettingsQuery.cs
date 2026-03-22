using MediatR;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Message.Application.Features.MessageSettings.Responses;

namespace TalkingAppMvp.APP.Message.Application.Features.MessageSettings.Queries_Commands;

public record GetInviteSettingsQuery(Guid UserId) : IRequest<InviteSettingsResponse>, ICacheableQuery
{
    public string CacheKey => $"InviteSettings:UserId:{UserId}";
    public int AbsoluteExpirationMinutes => 60;
    public int SlidingExpirationMinutes => 30;
}
