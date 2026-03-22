using MediatR;
using TalkingAppMvp.App.Shared.Application.Interfaces;
using TalkingAppMvp.APP.Message.Application.Features.MessageSettings.Responses;

namespace TalkingAppMvp.APP.Message.Application.Features.MessageSettings.Queries_Commands;

public record GetMessageSettingsQuery(Guid UserId) : IRequest<MessageSettingsResponse>, ICacheableQuery
{
    public string CacheKey => $"MessageSettings:UserId:{UserId}";
    public int AbsoluteExpirationMinutes => 60;
    public int SlidingExpirationMinutes => 30;
}
